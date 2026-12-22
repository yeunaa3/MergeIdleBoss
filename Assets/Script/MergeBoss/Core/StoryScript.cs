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
        AutoButton = 8,
        WaveInfo = 9,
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
            S(1, "CHƯƠNG 1  •  MÀN 1", "ĐỒNG XANH",
              "Chúa Quỷ đã đập vỡ Vương Miện Eldoria thành 4 mảnh và giấu khắp vương quốc. Mảnh đầu tiên nằm sau Đồng Xanh, nơi Tù Trưởng Sừng đang chặn đường. Giữ cổng thành!",
              "MẸO: Kéo 2 tháp CÙNG CẤP vào nhau để ghép thành tháp mạnh hơn. Thành có 3 mạng."),
            S(2, "CHƯƠNG 2  •  MÀN 2", "THẢO NGUYÊN VÀNG",
              "Tù Trưởng Sừng đã ngã, nhưng quái vẫn kéo về từ nhiều ngả. Tướng Giáp Đỏ canh giữ con đường dẫn tới mảnh vương miện kế tiếp.",
              "MẸO: Đặt tháp mạnh nhất gần cờ đích, và nhớ nâng cấp đều tay."),
            S(3, "CHƯƠNG 3  •  MÀN 3", "ĐỒNG LÚA",
              "Mảnh vỡ tỏa sáng khiến quái trong vùng trở nên điên cuồng. Quái Khổng Lồ kéo cả đàn lao vào đồng lúa, đừng để chúng giẫm nát làng.",
              "MẸO: Ghép tháp lên cấp cao đều tay, tháp cao bắn xa và đau hơn."),
            S(4, "CHƯƠNG 4  •  MÀN 4", "THẠI HỒ XANH",
              "Quanh hồ, quái được ma lực của Chúa Quỷ tiếp sức nên giáp dày hơn hẳn. Đại Pháp Sư Bóng Tối đang niệm phép gọi thêm quân. Hãy mạnh lên trước khi hắn xong!",
              "MẸO: Mở rương ở CỬA HÀNG, gắn hoặc ghép Rune trong TƯỚNG để mạnh hơn."),
            S(5, "CHƯƠNG 5  •  MÀN 5", "ĐỒI CỎ HOA",
              "Cửa ngõ cuối của Đồng Cỏ, mảnh vương miện đầu tiên ở ngay phía sau. Thủ Lĩnh Quỷ biết ta đến và đã dàn quân chờ sẵn. Thắng trận này, vùng cỏ sẽ được giải phóng!",
              "MẸO: Dùng kỹ năng Tướng để đánh Trùm, và đừng để quái lọt quá 3 lần."),
            S(6, "VÙNG BĂNG  •  MÀN 6", "ĐỒNG TUYẾT",
              "Có mảnh đầu rồi! Chúa Quỷ bỏ chạy lên phương Bắc, để lại bão tuyết và đàn quái đông cứng chặn đường. Mảnh thứ hai ở vùng băng này.",
              "MẸO: Quái ở vùng băng mạnh hơn hẳn. Hãy nâng cấp và ghép tháp cao hơn trước khi đánh."),
            S(7, "VÙNG BĂNG  •  MÀN 7", "HỒ BĂNG",
              "Mặt hồ đóng băng thành đường trượt, quái lao tới thành rất nhanh. Hai tháp đá canh hai đầu, đừng để chúng qua vạch đích!",
              "MẸO: Hai đường cùng đổ về một cổng. Đặt tháp mạnh ở ô gần đích để chặn cả hai."),
            S(8, "VÙNG BĂNG  •  MÀN 8", "NÚI TUYẾT",
              "Quái kéo ra từ cổng vòm đá dưới chân núi tuyết. Đường đi uốn lượn, nhiều ô đất để chặn đầu chúng. Mảnh vỡ đã ở gần rồi.",
              "MẸO: Ô đất ở khúc cua nhìn được nhiều đoạn đường, ưu tiên đặt tháp tầm xa ở đó."),
            S(9, "VÙNG BĂNG  •  MÀN 9", "RỪNG THÔNG BĂNG",
              "Rừng thông phủ tuyết im lặng đến đáng sợ. Quái vòng qua rừng rồi mới về đích, kiên nhẫn là chìa khóa. Sắp tới nơi giấu mảnh vỡ rồi!",
              "MẸO: Đường rất dài, hãy dồn tháp mạnh vào các ô ở giữa để bắn được cả hai nhánh."),
            S(10, "VÙNG BĂNG  •  MÀN CUỐI", "ĐỈNH BĂNG GIÁ",
              "Đỉnh núi băng, nơi giấu mảnh vương miện thứ hai. Quái đổ ra không ngừng từ hai cổng đá. Hạ Trùm là vùng băng được giải phóng!",
              "MẸO: Dùng kỹ năng Tướng đúng lúc khi Trùm xuất hiện và nâng Tự ghép để không bị đầy bàn."),
            S(11, "VÙNG SA MẠC  •  MÀN 11", "HOANG MẠC",
              "Có hai mảnh rồi! Dấu vết Chúa Quỷ dẫn xuống sa mạc nóng như lò nướng. Cát bỏng chân, quái lao tới càng hăng. Giữ vững cổng thành!",
              "MẸO: Đường sa mạc dài, quái đến từ hai cổng. Hãy đặt tháp mạnh ở các ô gần đích."),
            S(12, "VÙNG SA MẠC  •  MÀN 12", "BÃI XƯƠNG KHÔ",
              "Xương khổng lồ nằm rải rác, dấu tích của những kẻ từng cản đường Chúa Quỷ. Lối đi dài và ngoằn ngoèo, hãy quan sát kỹ từng khúc cua.",
              "MẸO: Các khúc cua nhìn được nhiều đoạn đường, đặt tháp tầm xa ở đó."),
            S(13, "VÙNG SA MẠC  •  MÀN 13", "THÀNH CỔ",
              "Tàn tích thành cổ giữa sa mạc, đường rẽ như mê cung. Hai lối vào, một lối ra. Mảnh vỡ thứ ba chắc chắn nằm đâu đó trong này.",
              "MẸO: Cả hai đường đều đổ về một đoạn cuối. Gom tháp mạnh vào đó."),
            S(14, "VÙNG SA MẠC  •  MÀN 14", "ĐỒI CÁT VÀNG",
              "Đồi cát chói mắt, quái xuất hiện từ hai hướng nhưng cùng về một đích. Qua được đây là tới ốc đảo cuối cùng.",
              "MẸO: Đường thứ hai ngắn hơn, canh chừng tháp ở ô giữa bản đồ."),
            S(15, "VÙNG SA MẠC  •  MÀN CUỐI", "ỐC ĐẢO",
              "Ốc đảo xanh mát cuối sa mạc, nơi cất giữ mảnh vương miện thứ ba. Chỉ có một đường nhưng quái đông như kiến. Giữ vững thành!",
              "MẸO: Một đường duy nhất rất dài. Ghép tháp cao và dùng kỹ năng Tướng khi Trùm đến."),
            S(16, "VÙNG NÚI LỬA  •  MÀN 16", "ĐẤT CHÁY",
              "Ba mảnh đã về tay ta! Giờ chỉ còn mảnh cuối trong sào huyệt Chúa Quỷ. Núi lửa nóng rực, dung nham chảy sát bờ thành.",
              "MẸO: Hai đường nhập làm một ở cột bên phải. Đặt tháp mạnh ở đó."),
            S(17, "VÙNG NÚI LỬA  •  MÀN 17", "ĐỒNG TRO TÀN",
              "Tro tàn phủ kín đồng khô, quái đổ về từ hai phía. Đường dài, cứ bình tĩnh mà bắn.",
              "MẸO: Cả hai đường đều kết thúc ở góc trên bên phải."),
            S(18, "VÙNG NÚI LỬA  •  MÀN 18", "HẺM THAN HỒNG",
              "Hẻm than hồng chỉ có một cổng, nhưng giữa đường quái chia hai ngả. Phải canh cả hai đầu!",
              "MẸO: Đặt tháp gần ngã rẽ ở giữa để bắn được cả hai nhánh."),
            S(19, "VÙNG NÚI LỬA  •  MÀN 19", "VỰC DUNG NHAM",
              "Vực dung nham sôi sục, hai cổng bên phải xả quái liên tục. Ngục Lửa của Chúa Quỷ chỉ còn cách một bước.",
              "MẸO: Đoạn cuối dưới đáy vực là nơi mọi quái đều đi qua."),
            S(20, "VÙNG NÚI LỬA  •  MÀN CUỐI", "NGỤC LỬA",
              "Ngục Lửa, sào huyệt cuối cùng của Chúa Quỷ! Mảnh vương miện cuối cùng ở ngay sau hắn. Thắng trận này, Eldoria sẽ có lại vương miện!",
              "MẸO: Hai đường nhập lại giữa bản đồ. Giữ kỹ năng Tướng cho Trùm cuối."),
        };

        private static MapStoryInfo S(int id, string tag, string title, string body, string tip)
        {
            return new MapStoryInfo(id, tag, title, HeroId.Aldric, body, tip);
        }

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
            if (mapId >= 16)
            {
                return new[]
                {
                    new DialogueLine("Núi lửa, sào huyệt của Chúa Quỷ! Có " + GameBalance.MapSlotCount(mapId) + " ô đất, đặt tháp mạnh nhất gần cờ đích.", GuideFocusTarget.None),
                    new DialogueLine("Nóng quá! Bắn liên tục tháp sẽ QUÁ NHIỆT và bắn chậm. Thấy tháp bốc khói thì CHẠM để hạ nhiệt.", GuideFocusTarget.None),
                };
            }
            if (mapId >= 11)
            {
                return new[]
                {
                    new DialogueLine("Sa mạc! Có " + GameBalance.MapSlotCount(mapId) + " ô đất, đặt tháp mạnh nhất gần cờ đích.", GuideFocusTarget.None),
                    new DialogueLine("Ô MẶT TRỜI phát sáng luôn đổi chỗ. Kéo tháp mạnh nhất vào đó để bắn nhanh gấp rưỡi (x1.5)!", GuideFocusTarget.None),
                };
            }
            if (mapId >= 6)
            {
                return new[]
                {
                    new DialogueLine("Vùng băng! Có " + GameBalance.MapSlotCount(mapId) + " ô đất, đặt tháp mạnh nhất gần cờ đích.", GuideFocusTarget.None),
                    new DialogueLine("Tháp sẽ bị ĐÓNG BĂNG và bắn rất chậm. Hãy CHẠM liên tục vào tháp để phá băng, phá xong còn bắn nhanh hơn.", GuideFocusTarget.None),
                };
            }
            switch (mapId)
            {
                case 1:
                    return new[]
                    {
                        new DialogueLine(
                            "Chào Tư Lệnh, ta là Sir Aldric! Chúa Quỷ đã đập vỡ Vương Miện Eldoria thành 4 mảnh. Chỉ bạn biết Thuật Hợp Nhất để ghép tháp, giúp ta tìm lại chúng nhé!",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Nhìn lên trên: ĐỢT cho biết bạn đang ở đợt nào (hạ Trùm ở ĐỢT 3 là qua màn), còn ♥ là số MẠNG của thành. Quái lọt qua cổng thì mất 1 mạng, hết 3 mạng là phải làm lại!",
                            GuideFocusTarget.WaveInfo
                        ),
                        new DialogueLine(
                            "Ta sẽ chỉ bạn từng bước. Cứ làm theo ngón tay chỉ nhé!",
                            GuideFocusTarget.None
                        ),
                    };

                case 2:
                    return new[]
                    {
                        new DialogueLine(
                            "Thảo Nguyên Vàng! Quái kéo tới từ nhiều ngả, hãy đặt tháp chặn các đường và canh cờ đích.",
                            GuideFocusTarget.MapCenter
                        ),
                    };

                case 3:
                    return new[]
                    {
                        new DialogueLine(
                            "Đồng lúa! Quái ở đây đông và hung hăng hơn. Ghép tháp lên cao rồi canh cờ đích nhé!",
                            GuideFocusTarget.MapCenter
                        ),
                    };

                case 4:
                    return new[]
                    {
                        new DialogueLine(
                            "Quái quanh hồ được ma lực tiếp sức nên giáp dày hơn. Mở rương ở CỬA HÀNG, gắn hoặc GHÉP Rune trong TƯỚNG để mạnh thêm.",
                            GuideFocusTarget.MapCenter
                        ),
                    };

                default:
                    return new[]
                    {
                        new DialogueLine(
                            "Mảnh vương miện đầu tiên ở ngay phía sau! Dùng kỹ năng Tướng đánh Trùm và đừng để quái lọt quá 3 lần.",
                            GuideFocusTarget.MapCenter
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
                case 1: return "1/8  •  THÁP TỰ SINH";
                case 2: return "2/8  •  GHÉP THÁP";
                case 3: return drawerOpen ? "3/8  •  MUA" : "3/8  •  NÂNG CẤP";
                case 4: return "4/8  •  RA LỆNH";
                case 5: return "5/8  •  TỰ ĐỘNG";
                case 6: return "6/8  •  TƯỚNG";
                case 7: return "7/8  •  CỬA HÀNG";
                default: return "8/8  •  QUÀ";
            }
        }

        public static string TutorialBody(int step, bool drawerOpen, bool heroCommandMode)
        {
            switch (step)
            {
                case 1:
                    return "Thanh này đếm ngược: ô sắp có tháp mới sẽ nháy xanh, thường nằm gần tháp cùng cấp để dễ ghép. Bàn đầy thì thanh chuyển cam, nhớ ghép bớt nhé! Khi đủ 2 tháp, hãy đọc xong rồi chạm để tiếp tục.";
                case 2:
                    return "Hai tháp đang nhấp nháy: kéo tháp này thả lên tháp kia để ghép thành tháp mạnh hơn.";
                case 3:
                    return drawerOpen
                        ? "Bấm nút MUA ở hàng TỰ ĐỘNG GHÉP. Ta tặng bạn đủ vàng rồi. Tháp sẽ tự ghép cặp mạnh nhất, khi bàn gần đầy thì ghép cặp yếu để dọn chỗ."
                        : "Thành thất thủ rồi, đừng nản! Dùng vàng để mạnh lên. Bấm NÂNG CẤP để mở bảng nâng cấp.";
                case 4:
                    return heroCommandMode
                        ? "Giờ chạm xuống con đường, Tướng sẽ chạy tới đó để đánh quái và nhặt Gem."
                        : "Tướng đã sẵn sàng giúp bạn! Bấm chân dung Tướng để chọn, rồi chạm xuống đường để ra lệnh.";
                case 5:
                    return "Bấm nút TỰ ĐỘNG: Tướng sẽ tự chạy tới quái gần nhất và đánh thay bạn.";
                case 6:
                    return "Bấm tab TƯỚNG ở thanh dưới để lên cấp Tướng, mở kỹ năng và gắn Rune.";
                case 7:
                    return "Bấm tab CỬA HÀNG ở thanh dưới để xem rương, vật tư và ưu đãi.";
                default:
                    return "Bạn đã học xong! Nhận quà tân thủ, rồi ghé CỬA HÀNG mở chiếc rương đầu tiên nhé.";
            }
        }

        // ---------------- Goi y cua Tuong hien len dau man hinh (khong chan thao tac) ----------------
        public const string HintSolar = "Ô MẶT TRỜI đang sáng: tháp đứng đó bắn nhanh gấp rưỡi (x1.5)! Kéo tháp mạnh nhất vào đó nhé.";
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
                case 0: return "Thành thất thủ rồi. Không sao, cày thêm vàng, NÂNG CẤP rồi ta quay lại mạnh hơn!";
                case 1: return "Quái đông quá! Hãy ghép tháp lên cao hơn và NÂNG CẤP thêm trước khi đánh lại.";
                default: return "Mảnh vương miện vẫn đang chờ ta. Có vàng là NÂNG CẤP ngay, rồi chiến tiếp!";
            }
        }

        /// <summary>Loi canh bao khi Trum xuat hien o Dot 10 cua tung Map (dung theo Trum trong art).</summary>
        public static DialogueLine[] GetBossWarningDialogue(int mapId)
        {
            string text;
            if (mapId >= 20) text = "CHÚA QUỶ XUẤT HIỆN! Hạ hắn để giành lại mảnh vương miện cuối cùng. Dồn hết kỹ năng Tướng vào hắn!";
            else if (mapId >= 16) text = "TRÙM NÚI LỬA XUẤT HIỆN! Dồn kỹ năng Tướng vào hắn trước khi hắn tới cờ!";
            else if (mapId >= 11) text = "TRÙM SA MẠC XUẤT HIỆN! Hắn rất bền, dồn kỹ năng Tướng vào hắn trước khi tới cổng!";
            else if (mapId >= 6) text = "TRÙM VÙNG BĂNG XUẤT HIỆN! Dồn kỹ năng Tướng vào hắn và đừng để hắn tới cổng!";
            else if (mapId == 1) text = "TRÙM XUẤT HIỆN! Tù Trưởng Sừng chặn đường, dồn kỹ năng vào hắn đi!";
            else if (mapId == 2) text = "Tướng Giáp Đỏ đã tới! Dồn kỹ năng Tướng và tháp mạnh nhất vào hắn!";
            else if (mapId == 3) text = "Quái Khổng Lồ xuất hiện! Dồn hết sức vào hắn trước khi hắn tới cổng!";
            else if (mapId == 4) text = "Đại Pháp Sư Bóng Tối bước ra! Dùng kỹ năng đúng lúc để hạ hắn nhanh.";
            else text = "THỦ LĨNH QUỶ XUẤT HIỆN! Hạ hắn để giành lại mảnh vương miện đầu tiên!";
            var focus = mapId <= 1 || mapId >= 6 ? GuideFocusTarget.SkillButtons : GuideFocusTarget.MapCenter;
            return new[] { new DialogueLine(text, focus) };
        }

        /// <summary>Huong dan dung KY NANG: hien 1 lan ngay khi nguoi choi mo duoc ky nang chu dong dau tien.</summary>
        public static DialogueLine[] GetSkillUseGuideDialogue()
        {
            return new[]
            {
                new DialogueLine(
                    "KỸ NĂNG chủ động đã mở! Khi vòng năng lượng đầy, bấm nút kỹ năng để Tướng tung chiêu vào đám quái.",
                    GuideFocusTarget.SkillButtons
                ),
            };
        }

        /// <summary>Huong dan lan dau mo bang NANG CAP.</summary>
        public static DialogueLine[] GetUpdateGuideDialogue()
        {
            return new[]
            {
                new DialogueLine(
                    "Đây là bảng NÂNG CẤP! Dùng Vàng để sinh tháp nhanh hơn, tăng sát thương và mở TỰ GHÉP. Tab CỔ VẬT bên cạnh tăng sức mạnh vĩnh viễn cho tháp.",
                    GuideFocusTarget.None
                ),
            };
        }

        /// <summary>Huong dan lan dau mo popup TUONG (Ky nang, Rune, Trang phuc, Chi so).</summary>
        public static DialogueLine[] GetHeroPopupGuideDialogue()
        {
            return new[]
            {
                new DialogueLine("Đây là 4 Tướng cùng ta tìm lại vương miện. Bấm chân dung để xem từng người.", GuideFocusTarget.None),
                new DialogueLine("Bấm RA TRẬN để cho Tướng đang xem ra chiến đấu (cần mở khóa bằng Kim Cương nếu chưa có).", GuideFocusTarget.None),
                new DialogueLine("Bấm LÊN CẤP bằng Gem Tím. Mỗi cấp cho 1 điểm kỹ năng để mở chiêu.", GuideFocusTarget.None),
                new DialogueLine("4 tab này là KỸ NĂNG (mở chiêu), RUNE (gắn đá, ghép 2 Rune giống nhau), TRANG PHỤC và CHỈ SỐ.", GuideFocusTarget.None),
            };
        }

        /// <summary>Huong dan lan dau mo popup CUA HANG (Ruong, Co vat, Vat tu, Uu dai).</summary>
        public static DialogueLine[] GetShopPopupGuideDialogue()
        {
            return new[]
            {
                new DialogueLine("Cửa hàng có 3 tab: RƯƠNG, VẬT TƯ và ƯU ĐÃI. Bấm để chuyển qua lại.", GuideFocusTarget.None),
                new DialogueLine("Ở tab RƯƠNG, dùng Kim Cương mở rương để nhận Rune, Kim Cương và Gem Tím. Rương càng xịn Rune càng nhiều sao.", GuideFocusTarget.None),
                new DialogueLine("Thanh BẢO ĐẢM đầy sau 10 lần mở sẽ chắc chắn ra Rune sao cao.", GuideFocusTarget.None),
                new DialogueLine("CỔ VẬT (tăng sức mạnh vĩnh viễn cho tháp) nằm ở bảng NÂNG CẤP ngoài màn chính, tab thứ hai.", GuideFocusTarget.None),
            };
        }
    }
}
