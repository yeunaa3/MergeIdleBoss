using System;

namespace MergeBoss.Core
{
    /// <summary>Khu vuc man hinh duoc khoet sang (Spotlight) khi Sir Aldric dang huong dan.</summary>
    public enum GuideFocusTarget
    {
        None = 0,
        HeroPortrait = 1,
        SkillButtons = 2,
        UpdateButton = 3,
        HeroButton = 4,
        ShopButton = 5,
        SpawnMergeBar = 6,
        MapCenter = 7,
    }

    /// <summary>Du lieu cot truyen cho man hinh Loading chuyen Map (Map 1..5).</summary>
    public sealed class MapStoryInfo
    {
        public readonly int MapId;
        public readonly string ChapterTag;
        public readonly string MapTitle;
        public readonly HeroId Narrator;
        public readonly string StoryBody;
        public readonly string TacticalTip;

        public MapStoryInfo(int mapId, string chapterTag, string mapTitle, HeroId narrator, string storyBody, string tacticalTip)
        {
            MapId = mapId;
            ChapterTag = chapterTag;
            MapTitle = mapTitle;
            Narrator = narrator;
            StoryBody = storyBody;
            TacticalTip = tacticalTip;
        }
    }

    /// <summary>Mot cau hoi thoai cua Sir Aldric dan dat nguoi choi (cham bat ky dau de tiep tuc).</summary>
    public sealed class DialogueLine
    {
        public readonly HeroId Speaker;
        public readonly string SpeakerTitle;
        public readonly string Text;
        public readonly GuideFocusTarget Focus;

        public DialogueLine(string text, GuideFocusTarget focus = GuideFocusTarget.None)
        {
            Speaker = HeroId.Aldric;
            SpeakerTitle = StoryScript.CommanderTitle;
            Text = text;
            Focus = focus;
        }
    }

    /// <summary>
    /// COT TRUYEN "ELDORIA MAT DIEN" - hai huoc kieu anime isekai (bua bua), loi huong dan cua Sir Aldric.
    ///
    /// Tom tat: Cong chua Eldoria dinh trieu hoi Anh Hung Huyen Thoai nhung triieu hoi nham nguoi dang an do mi: chinh la ban,
    /// Tu Lenh duy nhat biet THUAT HOP NHAT (2 thap giong nhau ghep thanh 1 thap manh hon). Chua Quy Nui Lua so ma + so bong toi
    /// nen TRO MAT TROI ve lam den ngu, ca vuong quoc chim trong dem. 5 vung dat, 5 Trum, moi con mot ly do ngo ngan.
    /// 4 Tuong: Aldric (mu duong, ham ho hieu), Sylva (keo kiet), Aelin (luoi), Vexia (ngau ngoai, me do de thuong).
    ///
    /// Thu tu huong dan Man 1: 7 buoc TAN TAY (xem TutorialTitle/Body). Cac man sau chi day co che moi cua man do.
    /// </summary>
    public static class StoryScript
    {
        public const string CommanderTitle = "SIR ALDRIC  •  HIỆP SĨ HĂNG HÁI";

        private static readonly MapStoryInfo[] MapStories =
        {
            new MapStoryInfo(
                1,
                "CHƯƠNG 1  •  MÀN 1",
                "ĐỒNG XANH",
                HeroId.Aldric,
                "Mặt Trời bị Chúa Quỷ đầu trộm mất, cả Eldoria tối thui như cái hố! Người đầu tiên cần đối mặt là Tù Trưởng Sừng, kẻ đang dỗi vì bữa tiệc nướng cừu không ai mời hắn. Giữ cổng thành, đừng để hắn ăn mất phần của chúng ta!",
                "MẸO: Kéo 2 tháp CÙNG CẤP vào nhau để ghép thành tháp mạnh hơn. Thành có 3 mạng."
            ),
            new MapStoryInfo(
                2,
                "CHƯƠNG 2  •  MÀN 2",
                "THẢO NGUYÊN VÀNG",
                HeroId.Aldric,
                "Vì mất Mặt Trời nên... thảo nguyên lại nóng? Không ai hiểu, nhưng Tướng Giáp Đỏ thì hiểu: mặc bộ giáp dày giữa trời nóng, cuốn kem của hắn tan chảy mất nên hắn nổi điên! Đã thế còn kéo cả đàn quái xuống ba con đường đất đòi bồi thường.",
                "MẸO: Đặt tháp mạnh nhất lên Ô MẶT TRỜI đang phát sáng để bắn nhanh gấp đôi."
            ),
            new MapStoryInfo(
                3,
                "CHƯƠNG 3  •  MÀN 3",
                "THUNG LŨNG BĂNG",
                HeroId.Aldric,
                "Ở đây Quái Tuyết Khổng Lồ đang tự xưng là \"idol số một Eldoria\"! Hắn bắt mọi người nghe hát (thực ra là gào) và đóng băng bất kỳ ai che tai. Sylva đang nắm chặt cái cung — vì cô ghét tiếng ồn hơn cả ghét mất một mũi tên.",
                "MẸO: Tháp bị đóng băng thì chạm vào để phá. Phá xong tháp bắn nhanh hơn một lúc."
            ),
            new MapStoryInfo(
                4,
                "CHƯƠNG 4  •  MÀN 4",
                "RỪNG BÓNG TỐI",
                HeroId.Aldric,
                "Đại Pháp Sư Bóng Tối đang bị sếp bắt TĂNG CA niệm phép suốt mấy tháng, vì mất Mặt Trời nên bóng tối cần bảo trì liên tục. Hắn stress đến mức chỉ muốn đánh ai đó để xả bớt. Thêm hai ổ nhện đồng nghiệp đứng chọc phá hai bên. Một ngày dài phía trước!",
                "MẸO: Mở rương ở CỬA HÀNG, gắn hoặc ghép Rune trong TƯỚNG để xuyên giáp quái."
            ),
            new MapStoryInfo(
                5,
                "CHƯƠNG 5  •  MÀN CUỐI",
                "NÚI LỬA",
                HeroId.Aldric,
                "Cuối cùng cũng tới hang ổ kẻ trộm! Chúa Quỷ Núi Lửa sợ ma, sợ bóng tối nên đã ăn cắp cả Mặt Trời về làm... đèn ngủ. Hắn đang ôm gối ngồi sau hai cổng dung nham, tay cầm đại báo tống. Hạ hắn và lấy Mặt Trời về trước khi cả vương quốc mọc nấm!",
                "MẸO: Bắn liên tục làm tháp nóng lên. Chạm tháp đang bốc khói để tưới nước hạ nhiệt."
            ),
        };

        public static MapStoryInfo GetMapStory(int mapId)
        {
            int idx = Math.Max(0, Math.Min(MapStories.Length - 1, mapId - 1));
            return MapStories[idx];
        }

        public static string SpeakerDisplayName(HeroId hero)
        {
            return CommanderTitle;
        }

        /// <summary>Loi thoai khi bat dau tung Map. Map 1 chi mo mau ngan roi vao huong dan tan tay; cac map sau day co che moi.</summary>
        public static DialogueLine[] GetMapIntroDialogue(int mapId)
        {
            switch (mapId)
            {
                case 1:
                    return new[]
                    {
                        new DialogueLine(
                            "Nhân danh Ánh Sáng, chào Tư Lệnh! Xin lỗi vì công chúa triệu hồi nhầm người... lúc đó bạn đang ăn dở tô mì. Nhưng nghe này: Chúa Quỷ đã trộm Mặt Trời làm đèn ngủ, Eldoria tối om, và chỉ bạn biết Thuật Hợp Nhất ghép tháp!",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Mỗi màn có 10 ĐỢT quái. Quái lọt qua cổng thì mất 1 MẠNG (thành có 3 mạng). Hạ Trùm ở ĐỢT 10 là qua màn, hẹn gặp lại trong cái hố tiếp theo!",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Đừng lo, ta sẽ cầm tay chỉ việc từng bước (ta mù đường nhưng mù cái gì chứ mù hướng dẫn thì không). Làm theo ngón tay chỉ, xong bước nào ta dẫn sang bước kế!",
                            GuideFocusTarget.None
                        ),
                    };

                case 2:
                    return new[]
                    {
                        new DialogueLine(
                            "Thảo Nguyên Vàng! Ba con đường, ba hướng quái — và ta nghe thấy tiếng gào khóc đòi kem từ xa. Đặt tháp chặn cả ba ngả nhé!",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Ô MẶT TRỜI phát sáng là tàn lửa sót lại, và nó đổi chỗ liên tục. Kéo tháp mạnh nhất vào đó để bắn nhanh gấp đôi. Có thể nâng cấp ô này trong NÂNG CẤP.",
                            GuideFocusTarget.UpdateButton
                        ),
                    };

                case 3:
                    return new[]
                    {
                        new DialogueLine(
                            "Thung Lũng Băng! Nghe như có ai đang hát phang... Ạ! Tiếng hát làm tháp của ta đóng băng từng cái một, bắn chậm hẳn.",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Thấy tháp bị đóng băng thì CHẠM vào nó nhiều lần để phá băng. Phá xong tháp bắn nhanh hơn một lúc. Không phá thì băng cũng tự tan, nhưng lâu hơn.",
                            GuideFocusTarget.None
                        ),
                    };

                case 4:
                    return new[]
                    {
                        new DialogueLine(
                            "Rừng Bóng Tối! Quái ở đây giáp dày vì... đã được tăng ca để chuẩn bị phục kích. Nhện đông như tháng cuối năm, cần mạnh hơn nữa!",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Mở rương ở CỬA HÀNG, rồi gắn hoặc GHÉP 2 Rune giống nhau trong TƯỚNG để lên bậc sao cao hơn. Đừng bỏ phí Rune nào, đây không phải lúc keo kiệt như Sylva!",
                            GuideFocusTarget.ShopButton
                        ),
                    };

                default:
                    return new[]
                    {
                        new DialogueLine(
                            "Núi Lửa Đen! Cả 10 ô đất đều mở. Phía sau hai cổng dung nham là Chúa Quỷ — đang ôm gối, cặp mắt thâm quầng, cầm Mặt Trời làm đèn ngủ.",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Nóng quá! Tháp bắn liên tục sẽ quá nhiệt và bắn chậm hẳn. Khi tháp bốc khói, CHẠM vào để tưới nước hạ nhiệt. Cháy tháp là ta không đền đâu nhé!",
                            GuideFocusTarget.None
                        ),
                    };
            }
        }

        /// <summary>
        /// Bai huong dan TAN TAY 7 buoc (Man 1). Moi buoc doi nguoi choi LAM THAT moi sang buoc ke.
        /// drawerOpen: chi dung o buoc 3 (bang NANG CAP da mo hay chua).
        /// </summary>
        public static string TutorialTitle(int step, bool drawerOpen)
        {
            switch (step)
            {
                case 1: return "BƯỚC 1/7  •  THÁP TỰ SINH";
                case 2: return "BƯỚC 2/7  •  GHÉP THÁP";
                case 3: return drawerOpen ? "BƯỚC 3/7  •  MUA NÂNG CẤP" : "BƯỚC 3/7  •  MỞ NÂNG CẤP";
                case 4: return "BƯỚC 4/7  •  RA LỆNH CHO TƯỚNG";
                case 5: return "BƯỚC 5/7  •  BẬT TỰ ĐỘNG";
                case 6: return "BƯỚC 6/7  •  GHÉ SẢNH TƯỚNG";
                default: return "BƯỚC 7/7  •  QUÀ TÂN THỦ";
            }
        }

        public static string TutorialBody(int step, bool drawerOpen, bool heroCommandMode)
        {
            switch (step)
            {
                case 1:
                    return "Tháp tự mọc trên các ô đất, bạn không cần làm gì cả. Cứ ngồi xem, chờ đủ 2 tháp xuất hiện là sang bước tiếp!";
                case 2:
                    return "Đặt ngón tay lên một tháp, kéo sang tháp cùng cấp rồi thả ra. Thuật Hợp Nhất sẽ biến hai thành một mạnh hơn hẳn!";
                case 3:
                    return drawerOpen
                        ? "Chạm nút MUA màu xanh để mua. Mua gì cũng được, ta tặng bạn đủ vàng rồi đó (bí mật đừng kể ai)!"
                        : "Vàng rơi từ quái, mà vàng thì để mạnh lên, không phải để ôm ngủ! Chạm NÂNG CẤP để mở bảng nâng cấp.";
                case 4:
                    return heroCommandMode
                        ? "Giỏi lắm! Giờ chạm xuống con đường, ta sẽ chạy tới đó (đều được, trừ cái hố), đánh quái và nhặt Gem."
                        : "Ta cũng ra trận được đấy! Chạm vào chân dung của ta ở góc dưới, rồi chạm xuống đường.";
                case 5:
                    return "Bận tay hay lười như Aelin thì bật TỰ ĐỘNG: ta tự chạy tới quái gần nhất, đánh thường và tung chiêu khi đầy năng lượng.";
                case 6:
                    return "Chạm TƯỚNG để vào Sảnh: lên cấp, mở kỹ năng, gắn Rune và đổi sang tướng khác (Vexia rất muốn được lên sân!).";
                default:
                    return "Xong hết rồi, Tư Lệnh giỏi nhất Eldoria! Nhận quà tân thủ, rồi ghé CỬA HÀNG mở chiếc rương đầu tiên nhé!";
            }
        }

        // ---------------- Goi y cua Tuong hien len dau man hinh (khong chan thao tac) ----------------
        public const string HintSolar = "Ô MẶT TRỜI đang sáng: tháp đứng đó bắn nhanh gấp đôi! Kéo tháp mạnh nhất vào đó nhé.";
        public const string HintIce = "Tháp bị ĐÓNG BĂNG, bắn rất chậm! Chạm vào tháp liên tục để phá băng, phá xong còn bắn nhanh hơn.";
        public const string HintHeat = "Tháp QUÁ NHIỆT rồi, bắn chậm lại! Chạm vào tháp đang bốc khói để tưới nước hạ nhiệt.";

        /// <summary>Ban day thap / thap dat cap toi da: nhac mo them o dat moi (chi nhac lan dau cho moi o).</summary>
        public static string HintNewSlot(string cost, bool maxedTower, bool canMerge = false)
        {
            if (!maxedTower && canMerge)
                return "Bàn đầy tháp rồi! Ghép các tháp giống nhau, hoặc chạm Ô KHÓA để mở thêm chỗ (cần " + cost + " vàng).";
            return maxedTower
                ? "Tháp đã đạt CẤP TỐI ĐA! Chạm vào Ô KHÓA để mở thêm chỗ đặt tháp (cần " + cost + " vàng)."
                : "Bàn đã đầy tháp rồi! Chạm vào Ô KHÓA để mở thêm chỗ đặt tháp mới (cần " + cost + " vàng).";
        }

        /// <summary>Khi thua (het mang, quay lai Dot 1): Tuong hien len nhac nguoi choi nang cap them.</summary>
        public static string DefeatHint(bool canAfford, int variant)
        {
            if (canAfford)
                return "Thành thất thủ rồi, nhưng bạn đang có vàng! Bấm NÂNG CẤP mua ngay để mạnh hơn rồi chiến lại nhé!";
            switch (variant % 3)
            {
                case 0: return "Ái da! Thành thất thủ rồi. Không sao, cày thêm vàng, NÂNG CẤP rồi ta quay lại mạnh hơn!";
                case 1: return "Quái đông như bán hạ giá! Hãy ghép tháp lên cao hơn và nhớ NÂNG CẤP thêm trước khi đánh lại.";
                default: return "Thua là mẹ thành công (nghe nói thế). Có vàng là NÂNG CẤP ngay, rồi chúng ta chiến tiếp!";
            }
        }

        /// <summary>Loi canh bao khi Trum xuat hien o Dot 10 cua tung Map (dung theo Trum trong art).</summary>
        public static DialogueLine[] GetBossWarningDialogue(int mapId)
        {
            switch (mapId)
            {
                case 1:
                    return new[]
                    {
                        new DialogueLine(
                            "TRÙM XUẤT HIỆN! Tù Trưởng Sừng đến đòi phần cừu nướng! Đừng để hắn tới cổng, dồn kỹ năng vào hắn đi!",
                            GuideFocusTarget.SkillButtons
                        ),
                    };
                case 2:
                    return new[]
                    {
                        new DialogueLine(
                            "Tướng Giáp Đỏ đã tới, vừa khóc vừa đập! Giữ tháp mạnh nhất trên Ô MẶT TRỜI rồi dồn lửa vào hắn!",
                            GuideFocusTarget.MapCenter
                        ),
                    };
                case 3:
                    return new[]
                    {
                        new DialogueLine(
                            "Quái Tuyết Khổng Lồ lên sân khấu! Phá băng cho tháp kịp thời, dốc hết sức và ai nhét bông ra đây cho Sylva với!",
                            GuideFocusTarget.MapCenter
                        ),
                    };
                case 4:
                    return new[]
                    {
                        new DialogueLine(
                            "Đại Pháp Sư Bóng Tối bước ra, tay cầm đơn xin nghỉ phép (bị từ chối)! Hắn dễ bị dồn kỹ năng, dùng kỹ năng đúng lúc nhé!",
                            GuideFocusTarget.MapCenter
                        ),
                    };
                default:
                    return new[]
                    {
                        new DialogueLine(
                            "CHÚA QUỶ NÚI LỬA TRỖI DẬY, ôm gối đi chạy cả đèn ngủ! Hạ hắn và lấy Mặt Trời về, nhân danh Ánh Sáng!",
                            GuideFocusTarget.MapCenter
                        ),
                    };
            }
        }

        /// <summary>Huong dan lan dau mo bang NANG CAP.</summary>
        public static DialogueLine[] GetUpdateGuideDialogue()
        {
            return new[]
            {
                new DialogueLine(
                    "Đây là bảng NÂNG CẤP! Dùng Vàng để sinh tháp nhanh hơn, tăng sát thương tháp, mở TỰ GHÉP và nâng chỉ số riêng của màn này. Hàng nào đủ vàng thì sáng lên.",
                    GuideFocusTarget.None
                ),
            };
        }

        /// <summary>Huong dan lan dau mo popup TUONG (Ky nang, Rune, Trang phuc, Chi so).</summary>
        public static DialogueLine[] GetHeroPopupGuideDialogue()
        {
            return new[]
            {
                new DialogueLine(
                    "Chào mừng tới SẢNH TƯỚNG! Chọn 1 trong 4 anh tài: ta (mù đường), Sylva (keo kiệt), Aelin (lười) hay Vexia (ngầu nhưng mê đồ dễ thương). Dùng Gem Tím để lên cấp, mỗi cấp cho điểm để mở kỹ năng.",
                    GuideFocusTarget.None
                ),
                new DialogueLine(
                    "Tab KỸ NĂNG: mở chiêu chủ động và nội tại. Tab RUNE: chạm Rune trong túi để gắn, cường hóa hoặc GHÉP 2 Rune giống nhau lên bậc sao cao hơn.",
                    GuideFocusTarget.None
                ),
            };
        }

        /// <summary>Huong dan lan dau mo popup CUA HANG (Ruong, Co vat, Vat tu, Uu dai).</summary>
        public static DialogueLine[] GetShopPopupGuideDialogue()
        {
            return new[]
            {
                new DialogueLine(
                    "Chào mừng tới CỬA HÀNG HOÀNG GIA (công chúa bảo giá không giảm giá đâu)! Mở RƯƠNG để nhận Rune, Kim Cương và Gem Tím. CỔ VẬT thì tăng sức mạnh vĩnh viễn cho từng loại tháp ở cả 5 màn.",
                    GuideFocusTarget.None
                ),
            };
        }
    }
}
