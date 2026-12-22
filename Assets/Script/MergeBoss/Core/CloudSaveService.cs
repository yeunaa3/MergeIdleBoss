using System;
using UnityEngine;
#if FIREBASE_ENABLED
using System.Collections.Generic;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Firestore;
#endif

namespace MergeBoss.Core
{
    /// <summary>Cau hinh dam may. Dang nhap Google dung FederatedOAuthProvider co san cua Firebase Auth (giong du an AOG): khong can plugin Google Sign-In va khong can Web client ID.</summary>
    public static class CloudConfig
    {
        public const string Collection = "saves";
        public const float AutoUploadSeconds = 120f;
        public const float MinUploadGap = 20f;
    }

    /// <summary>
    /// LUU DAM MAY bang Firebase (Google Sign-In -> Firebase Auth -> Firestore, moi nguoi 1 tai lieu saves/{uid}).
    /// Code that nam trong #if FIREBASE_ENABLED: khi chua cai SDK game van bien dich va chi luu may; cai SDK + them
    /// define FIREBASE_ENABLED la bat. Khong co mang thi bo qua im lang, ban luu may van la nguon chinh.
    /// </summary>
    public static class CloudSaveService
    {
        public static event Action StateChanged;

        static float _autoTimer;
        static float _lastUpload = -999f;
        static bool _busy;
        static string _status = "";

        public static string Status { get { return _status; } }

        /// <summary>Diem tien do de so sanh ban luu may va ban dam may (cao hon thang, bang nhau thi ban moi hon thang).</summary>
        public static long ProgressScore(PlayerData d)
        {
            if (d == null) return 0;
            return (long)d.HighestMapUnlocked * 1000000L + (long)d.HighestBossCleared * 10000L + (long)d.CurrentMap * 100L + d.CurrentWave;
        }

        static void Notify() { if (StateChanged != null) StateChanged(); }

#if FIREBASE_ENABLED
        static FirebaseAuth _auth;
        static FirebaseFirestore _db;
        static FirebaseUser _user;
        static bool _ready;

        public static bool Available { get { return _ready; } }
        public static bool SignedIn { get { return _ready && _user != null; } }
        public static bool IsGoogleLinked { get { return _user != null && !_user.IsAnonymous; } }
        public static string UserLabel
        {
            get
            {
                if (_user == null) return "";
                if (_user.IsAnonymous) return "Khách";
                if (!string.IsNullOrEmpty(_user.Email)) return _user.Email;
                return string.IsNullOrEmpty(_user.DisplayName) ? "Google" : _user.DisplayName;
            }
        }

        public static void Init(MergeGame game)
        {
            if (_ready || _busy) return;
            _busy = true;
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(t =>
            {
                _busy = false;
                if (t.IsFaulted || t.IsCanceled || t.Result != DependencyStatus.Available)
                {
                    _status = "Firebase lỗi: " + (t.Exception != null ? t.Exception.GetBaseException().Message : t.Result.ToString());
                    Debug.LogWarning("[Cloud] " + _status);
                    Notify();
                    return;
                }
                _auth = FirebaseAuth.DefaultInstance;
                _db = FirebaseFirestore.DefaultInstance;
                _user = _auth.CurrentUser;   // Firebase tu nho phien dang nhap cu
                _ready = true;
                if (_user == null)
                {
                    // Chua co tai khoan: tu dang nhap AN DANH de luon co UID luu dam may (lien ket Google sau)
                    _auth.SignInAnonymouslyAsync().ContinueWithOnMainThread(t2 =>
                    {
                        if (!(t2.IsFaulted || t2.IsCanceled) && t2.Result != null) _user = t2.Result.User;
                        _status = SignedIn ? "Đã kết nối đám mây" : "Chưa kết nối đám mây";
                        Notify();
                        if (SignedIn) SyncOnStart(game, null);
                    });
                    return;
                }
                _status = "Đã đăng nhập: " + UserLabel;
                Notify();
                SyncOnStart(game, null);
            });
        }

        /// <summary>Lien ket / dang nhap Google bang FederatedOAuthProvider (mo trinh duyet cua may). Chi chay tren thiet bi, Editor se bao khong ho tro.</summary>
        public static void SignInGoogle(Action<bool, string> done)
        {
            if (!_ready) { if (done != null) done(false, "Firebase chưa sẵn sàng (kiểm tra mạng)"); return; }
            if (_busy) { if (done != null) done(false, "Đang xử lý đăng nhập..."); return; }
#if UNITY_EDITOR
            if (done != null) done(false, "Đăng nhập Google chỉ chạy trên APK Android (bật Google + SHA-1 trên Firebase Console)");
#else
            _busy = true;
            var providerData = new FederatedOAuthProviderData
            {
                ProviderId = "google.com",
                Scopes = new[] { "profile", "email" },
                CustomParameters = new Dictionary<string, string> { { "prompt", "select_account" } },
            };
            var provider = new FederatedOAuthProvider(providerData);

            if (_user != null && _user.IsAnonymous)
            {
                // Giu nguyen UID an danh, gan them Google vao do
                _user.LinkWithProviderAsync(provider).ContinueWithOnMainThread(t =>
                {
                    if (!(t.IsFaulted || t.IsCanceled) && t.Result != null && t.Result.User != null)
                    {
                        FinishGoogle(t.Result.User, done);
                        return;
                    }
                    if (IsCredentialCollision(t.Exception))
                    {
                        // Gmail nay da tung dung o may khac -> dang nhap vao tai khoan Google cu
                        SignInWithProvider(provider, done);
                        return;
                    }
                    _busy = false;
                    string msg = (t.IsCanceled || IsCancelled(t.Exception)) ? "Đã huỷ đăng nhập Google" : "Liên kết Google lỗi: " + ShortError(t.Exception);
                    _status = msg;
                    Notify();
                    if (done != null) done(false, msg);
                });
                return;
            }
            SignInWithProvider(provider, done);
#endif
        }

#if !UNITY_EDITOR
        static void SignInWithProvider(FederatedOAuthProvider provider, Action<bool, string> done)
        {
            _auth.SignInWithProviderAsync(provider).ContinueWithOnMainThread(t =>
            {
                if (t.IsFaulted || t.IsCanceled || t.Result == null || t.Result.User == null)
                {
                    _busy = false;
                    string msg = (t.IsCanceled || IsCancelled(t.Exception)) ? "Đã huỷ đăng nhập Google" : "Đăng nhập Google lỗi: " + ShortError(t.Exception);
                    _status = msg;
                    Notify();
                    if (done != null) done(false, msg);
                    return;
                }
                FinishGoogle(t.Result.User, done);
            });
        }

        static void FinishGoogle(FirebaseUser user, Action<bool, string> done)
        {
            _busy = false;
            _user = user;
            _status = "Đã đăng nhập Google: " + UserLabel;
            Notify();
            if (done != null) done(true, UserLabel);
        }

        static bool IsCredentialCollision(AggregateException ex)
        {
            if (ex == null) return false;
            foreach (Exception inner in ex.Flatten().InnerExceptions)
            {
                var fb = inner as FirebaseException;
                if (fb == null) continue;
                int c = fb.ErrorCode;
                if (c == (int)AuthError.CredentialAlreadyInUse || c == (int)AuthError.AccountExistsWithDifferentCredentials || c == (int)AuthError.EmailAlreadyInUse) return true;
            }
            return false;
        }

        static bool IsCancelled(AggregateException ex)
        {
            if (ex == null) return false;
            foreach (Exception inner in ex.Flatten().InnerExceptions)
            {
                var fb = inner as FirebaseException;
                if (fb != null && (fb.ErrorCode == (int)AuthError.Cancelled || fb.ErrorCode == (int)AuthError.WebContextCancelled)) return true;
            }
            return false;
        }

        static string ShortError(AggregateException ex)
        {
            if (ex == null) return "không rõ";
            foreach (Exception inner in ex.Flatten().InnerExceptions)
            {
                var fb = inner as FirebaseException;
                if (fb != null) return "(" + fb.ErrorCode + ") " + fb.Message;
            }
            return ex.InnerException != null ? ex.InnerException.Message : ex.Message;
        }
#endif

        /// <summary>Dang xuat Google, quay lai tai khoan khach (an danh moi).</summary>
        public static void SignOut()
        {
            if (!_ready) return;
            _auth.SignOut();
            _user = null;
            _auth.SignInAnonymouslyAsync().ContinueWithOnMainThread(t =>
            {
                if (!(t.IsFaulted || t.IsCanceled) && t.Result != null) _user = t.Result.User;
                _status = "Đã đăng xuất";
                Notify();
            });
        }

        static void Upload(string json, long savedUnix, long score, Action<bool> done)
        {
            var doc = new Dictionary<string, object>
            {
                { "json", json },
                { "savedUnix", savedUnix },
                { "score", score },
                { "v", 1 },
                { "name", UserLabel },
            };
            _db.Collection(CloudConfig.Collection).Document(_user.UserId).SetAsync(doc).ContinueWithOnMainThread(t =>
            {
                bool ok = !(t.IsFaulted || t.IsCanceled);
                if (!ok) Debug.LogWarning("[Cloud] Upload loi: " + (t.Exception != null ? t.Exception.GetBaseException().Message : "huy"));
                if (done != null) done(ok);
            });
        }

        static void Download(Action<bool, string, long> done)
        {
            _db.Collection(CloudConfig.Collection).Document(_user.UserId).GetSnapshotAsync().ContinueWithOnMainThread(t =>
            {
                if (t.IsFaulted || t.IsCanceled) { if (done != null) done(false, null, 0); return; }
                DocumentSnapshot snap = t.Result;
                if (!snap.Exists) { if (done != null) done(true, null, 0); return; }
                string json = snap.ContainsField("json") ? snap.GetValue<string>("json") : null;
                long unix = snap.ContainsField("savedUnix") ? snap.GetValue<long>("savedUnix") : 0;
                if (done != null) done(true, json, unix);
            });
        }
#else
        public static bool Available { get { return false; } }
        public static bool SignedIn { get { return false; } }
        public static bool IsGoogleLinked { get { return false; } }
        public static string UserLabel { get { return ""; } }

        public static void Init(MergeGame game) { _status = "Chưa cài Firebase"; }

        public static void SignInGoogle(Action<bool, string> done)
        {
            if (done != null) done(false, "Chưa cài Firebase (xem docs/FIREBASE_SETUP.md)");
        }

        public static void SignOut() { }

        static void Upload(string json, long savedUnix, long score, Action<bool> done) { if (done != null) done(false); }
        static void Download(Action<bool, string, long> done) { if (done != null) done(false, null, 0); }
#endif

        // ---------------- Dong bo (dung chung) ----------------

        /// <summary>Luc vao game / vua dang nhap: lay ban dam may, neu tien do cao hon thi nap, nguoc lai thi day ban may len.</summary>
        public static void SyncOnStart(MergeGame game, Action<string> toast)
        {
            if (game == null || !SignedIn) return;
            Download((ok, json, unix) =>
            {
                if (!ok) return;   // khong co mang: giu ban may
                PlayerData cloud = null;
                if (!string.IsNullOrEmpty(json))
                {
                    try { cloud = PlayerData.FromJson(json); } catch (Exception) { cloud = null; }
                }
                long cs = ProgressScore(cloud), ls = ProgressScore(game.Data);
                bool cloudWins = cloud != null && (cs > ls || (cs == ls && unix > game.Data.LastOnlineUnix + 30));
                if (cloudWins && game.LoadFromJson(json))
                {
                    _status = "Đã tải tiến độ từ đám mây";
                    if (toast != null) toast("ĐÃ ĐỒNG BỘ TỪ ĐÁM MÂY!");
                    Notify();
                    return;
                }
                UploadNow(game, true, null);
            });
        }

        /// <summary>Day ban luu hien tai len dam may (bo qua neu chua dang nhap; force=true bo gioi han tan suat).</summary>
        public static void UploadNow(MergeGame game, bool force, Action<bool> done)
        {
            if (game == null || !SignedIn) { if (done != null) done(false); return; }
            if (!force && Time.realtimeSinceStartup - _lastUpload < CloudConfig.MinUploadGap) { if (done != null) done(false); return; }
            _lastUpload = Time.realtimeSinceStartup;
            string json = game.ExportSaveJson();
            Upload(json, game.Data.LastOnlineUnix, ProgressScore(game.Data), ok =>
            {
                _status = ok ? "Đã lưu đám mây " + DateTime.Now.ToString("HH:mm") : "Lưu đám mây thất bại";
                Notify();
                if (done != null) done(ok);
            });
        }

        /// <summary>Tai ban dam may va ghi de ban may (nut TAI).</summary>
        public static void RestoreNow(MergeGame game, Action<bool, string> done)
        {
            if (game == null || !SignedIn) { if (done != null) done(false, "Chưa đăng nhập Google"); return; }
            Download((ok, json, unix) =>
            {
                if (!ok) { if (done != null) done(false, "Không có mạng hoặc lỗi Firebase"); return; }
                if (string.IsNullOrEmpty(json)) { if (done != null) done(false, "Chưa có bản lưu trên đám mây"); return; }
                bool loaded = game.LoadFromJson(json);
                if (done != null) done(loaded, loaded ? "ĐÃ TẢI BẢN LƯU ĐÁM MÂY!" : "Bản lưu đám mây bị hỏng");
            });
        }

        /// <summary>Goi moi frame (StageController): tu dong day len moi AutoUploadSeconds.</summary>
        public static void Tick(MergeGame game, float dt)
        {
            if (!SignedIn) return;
            _autoTimer += dt;
            if (_autoTimer < CloudConfig.AutoUploadSeconds) return;
            _autoTimer = 0f;
            UploadNow(game, false, null);
        }
    }
}
