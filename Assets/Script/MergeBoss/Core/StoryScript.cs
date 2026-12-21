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
                "Vì mất Mặt Trời nên... thảo nguyên lại nóng? Không ai hiểu, nhưng Tướng Giáp Đỏ thì hiểu: mặc bộ giáp dày giữa trời nóng, cuốn kem của hắn tan chảy mất nên hắn nổi điên! Đã thế còn kéo cả đàn quái xuống đòi bồi thường.",
                "MẸO: Đặt tháp mạnh nhất gần cờ đích, và nhớ nâng cấp đều tay."
            ),
            new MapStoryInfo(
                3,
                "CHƯƠNG 3  •  MÀN 3",
                "ĐỒNG LÚA",
                HeroId.Aldric,
                "Cánh đồng lúa chín vàng, nhưng Quái Khổng Lồ đang tự xưng là \"idol số một Eldoria\"! Hắn bắt mọi người nghe hát (thực ra là gào) khiến cả đàn quái hào hứng chạy tới. Sylva đang nắm chặt cái cung — vì cô ghét tiếng ồn hơn cả ghét mất một mũi tên.",
                "MẸO: Ghép tháp lên cấp cao đều tay, tháp cao bắn xa và đau hơn."
            ),
            new MapStoryInfo(
                4,
                "CHƯƠNG 4  •  MÀN 4",
                "THẠI HỒ XANH",
                HeroId.Aldric,
                "Đại Pháp Sư Bóng Tối đang bị sếp bắt TĂNG CA niệm phép suốt mấy tháng, vì mất Mặt Trời nên bóng tối cần bảo trì liên tục. Hắn stress đến mức chỉ muốn đánh ai đó để xả bớt. Thêm hai ổ nhện đồng nghiệp đứng chọc phá hai bên. Một ngày dài phía trước!",
                "MẸO: Mở rương ở CỬA HÀNG, gắn hoặc ghép Rune trong TƯỚNG để mạnh hơn."
            ),
            new MapStoryInfo(
                5,
                "CHƯƠNG 5  •  MÀN 5",
                "ĐỒI CỎ HOA",
                HeroId.Aldric,
                "Cuối cùng cũng tới gần hang ổ kẻ trộm! Chúa Quỷ Núi Lửa sợ ma, sợ bóng tối nên đã ăn cắp cả Mặt Trời về làm... đèn ngủ. Hạ đám quái canh cổng và lấy Mặt Trời về trước khi cả vương quốc mọc nấm!",
                "MẸO: Dùng kỹ năng Tướng để đánh Trùm, và đừng để quái lọt quá 3 lần."
            ),
            new MapStoryInfo(
                6,
                "VÙNG BĂNG  •  MÀN 6",
                "ĐỒNG TUYẾT",
                HeroId.Aldric,
                "Lấy lại Mặt Trời xong thì... tuyết rơi! Chúa Quỷ bỏ chạy lên phương Bắc và để lại cả đàn quái đông cứng đòi chăn ấm. Đường đi lúc xám lúc xanh bóng loáng, giữ vững cổng thành nhé!",
                "MẸO: Quái ở vùng băng mạnh hơn hẳn. Hãy nâng cấp và ghép tháp cao hơn trước khi đánh."
            ),
            new MapStoryInfo(
                7,
                "VÙNG BĂNG  •  MÀN 7",
                "HỒ BĂNG",
                HeroId.Aldric,
                "Hồ đóng băng thành một con đường trượt khổng lồ, quái trượt vèo vèo tới thành. Hai tháp đá canh hai đầu, đừng để chúng trượt qua vạch đích!",
                "MẸO: Hai đường cùng đổ về một cổng. Đặt tháp mạnh ở ô gần đích để chặn cả hai."
            ),
            new MapStoryInfo(
                8,
                "VÙNG BĂNG  •  MÀN 8",
                "NÚI TUYẾT",
                HeroId.Aldric,
                "Dưới chân núi tuyết, quái lũ lượt kéo ra từ cổng vòm đá. Đường đi uốn lượn như sợi mì, bạn có nhiều ô đất để chặn đầu chúng.",
                "MẸO: Ô đất ở khúc cua nhìn được nhiều đoạn đường, ưu tiên đặt tháp tầm xa ở đó."
            ),
            new MapStoryInfo(
                9,
                "VÙNG BĂNG  •  MÀN 9",
                "RỪNG THÔNG BĂNG",
                HeroId.Aldric,
                "Rừng thông phủ tuyết im lặng đến đáng sợ. Quái xuất hiện từ hai tháp đá phía dưới và vòng lên trên rồi mới về đích bên trái. Kiên nhẫn là chìa khóa!",
                "MẸO: Đường rất dài, hãy dồn tháp mạnh vào các ô ở giữa để bắn được cả hai nhánh."
            ),
            new MapStoryInfo(
                10,
                "VÙNG BĂNG  •  MÀN CUỐI",
                "ĐỈNH BĂNG GIÁ",
                HeroId.Aldric,
                "Đỉnh núi băng giá, nơi Chúa Quỷ trốn trong cung điện lạnh ngắt. Hai cổng vòm đá phun quái ra không ngừng. Vượt qua màn này là bạn thật sự thắng cả hai vùng đất!",
                "MẸO: Dùng kỹ năng Tướng đúng lúc khi Trùm xuất hiện và nâng Tự ghép để không bị đầy bàn."
            ),
            new MapStoryInfo(
                11,
                "VÙNG SA MẠC  •  MÀN 11",
                "HOANG MẠC",
                HeroId.Aldric,
                "Rời vùng băng là tới sa mạc nóng như lò nướng! Cát bỏng chân, quái thì khát nước nên chạy càng hăng. Giữ cổng, đừng để chúng tới được cái giếng của ta!",
                "MẸO: Đường sa mạc dài, quái đến từ hai cổng. Hãy đặt tháp mạnh ở các ô gần đích."
            ),
            new MapStoryInfo(
                12,
                "VÙNG SA MẠC  •  MÀN 12",
                "BÃI XƯƠNG KHÔ",
                HeroId.Aldric,
                "Những bộ xương khổng lồ nằm rải rác, nghe nói là của những kẻ đi lạc không chịu hỏi đường. Lối đi duy nhất dài và ngòe ngoèo, quan sát kỹ từng khúc cua.",
                "MẸO: Các khúc cua nhìn được nhiều đoạn đường, đặt tháp tầm xa ở đó."
            ),
            new MapStoryInfo(
                13,
                "VÙNG SA MẠC  •  MÀN 13",
                "THÀNH CỔ",
                HeroId.Aldric,
                "Tàn tích thành cổ giữa sa mạc, các con đường cứ rẽ trái rẽ phải như mê cung. Hai lối vào, một lối ra ở góc trên bên phải. Đừng để quái lạc đường mà vẫn tới nơi!",
                "MẸO: Cả hai đường đều đổ về một đoạn cuối. Gom tháp mạnh vào đó."
            ),
            new MapStoryInfo(
                14,
                "VÙNG SA MẠC  •  MÀN 14",
                "ĐỒI CÁT VÀNG",
                HeroId.Aldric,
                "Đồi cát vàng chói mắt, quái xuất hiện từ tháp đá góc trên và cổng vòm ở giữa. Mỗi bên một đường, nhưng cùng về một đích. Ta không nghe thấy tiếng quái thở, vì cát nóng quá!",
                "MẸO: Đường thứ hai ngắn hơn, canh chừng tháp ở ô giữa bản đồ."
            ),
            new MapStoryInfo(
                15,
                "VÙNG SA MẠC  •  MÀN CUỐI",
                "ỐC ĐẢO",
                HeroId.Aldric,
                "Ốc đảo xanh mát cuối sa mạc, nơi Chúa Quỷ từng lặn trốn. Đường đi quá dài, chỉ có một cổng nhưng quái đông như kiến. Giữ vững thành để hoàn thành chuyến viễn chinh!",
                "MẸO: Một đường duy nhất rất dài. Ghép tháp cao và dùng kỹ năng Trùm khi hắn đến."
            ),
            new MapStoryInfo(
                16,
                "VÙNG NÚI LỬA  •  MÀN 16",
                "ĐẤT CHÁY",
                HeroId.Aldric,
                "Vùng núi lửa nóng rực, dung nham chảy sát bờ thành. Quái đổ ra từ tháp đá bên trái và cổng vòm góc phải, rồi hợp lại thành một đường. Giữ vững hàng phòng thủ nhé!",
                "MẸO: Hai đường nhập làm một ở cột bên phải. Đặt tháp mạnh ở đó."
            ),
            new MapStoryInfo(
                17,
                "VÙNG NÚI LỬA  •  MÀN 17",
                "ĐỒNG TRO TÀN",
                HeroId.Aldric,
                "Đồng tro tàn trải dài, cây khô trơ trụi. Cổng vòm góc trái và tháp đá bên trái cùng đổ quái về góc phải phía trên. Đường dài, tha hồ bắn!",
                "MẸO: Cả hai đường đều kết thúc ở góc trên bên phải."
            ),
            new MapStoryInfo(
                18,
                "VÙNG NÚI LỬA  •  MÀN 18",
                "HẺM THAN HỒNG",
                HeroId.Aldric,
                "Hẻm than hồng chỉ có một cổng, nhưng giữa đường quái chia hai ngả: một đi về cờ bên phải, một về cờ bên trái. Phải canh cả hai đầu!",
                "MẸO: Đặt tháp gần ngã rẽ ở giữa để bắn được cả hai nhánh."
            ),
            new MapStoryInfo(
                19,
                "VÙNG NÚI LỬA  •  MÀN 19",
                "VỰC DUNG NHAM",
                HeroId.Aldric,
                "Vực dung nham sôi sục, hai cổng vòm bên phải thi nhau xả quái. Hai đường nhập lại ở đáy vực rồi chạy về hai lá cờ bên trái.",
                "MẸO: Đoạn cuối dưới đáy vực là nơi mọi quái đều đi qua."
            ),
            new MapStoryInfo(
                20,
                "VÙNG NÚI LỬA  •  MÀN CUỐI",
                "NGỤC LỬA",
                HeroId.Aldric,
                "Ngục Lửa, sào huyệt cuối cùng của Chúa Quỷ! Hai cổng vòm trên cao, quái đổ xuống dồn dập. Vượt qua đây là trả lại vương miện cho Eldoria!",
                "MẸO: Hai đường nhập lại giữa bản đồ. Giữ kỹ năng Tướng cho Trùm cuối."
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
            if (mapId >= 16)
            {
                return new[]
                {
                    new DialogueLine(
                        "Núi lửa! Dung nham sôi ngay sát đường đi. Có " + GameBalance.MapSlotCount(mapId) + " ô đất, đặt tháp mạnh nhất gần cờ đích và đừng để quái qua vạch.",
                        GuideFocusTarget.None
                    ),
                    new DialogueLine(
                        "Nóng quá! Tháp bắn liên tục sẽ QUÁ NHIỆT và bắn chậm hẳn. Khi tháp bốc khói, CHẠM vào để tưới nước hạ nhiệt nhé!",
                        GuideFocusTarget.None
                    ),
                };
            }
            if (mapId >= 11)
            {
                return new[]
                {
                    new DialogueLine(
                        "Sa mạc! Cát nóng, đường đi quanh co. Có " + GameBalance.MapSlotCount(mapId) + " ô đất, đặt tháp mạnh nhất gần cổng đích rồi nhớ đừng để quái qua vạch.",
                        GuideFocusTarget.None
                    ),
                    new DialogueLine(
                        "Mẹo hay: ô MẶT TRỜI phát sáng luôn đổi chỗ. Kéo tháp mạnh nhất vào đó để bắn nhanh gấp RƯỠI (x1.5)!",
                        GuideFocusTarget.None
                    ),
                };
            }
            if (mapId >= 6)
            {
                return new[]
                {
                    new DialogueLine(
                        "Vùng băng! Đường đi vừa là đá vừa là băng, quái trượt nhanh hơn bạn nghĩ. Có " + GameBalance.MapSlotCount(mapId) + " ô đất, hãy đặt tháp mạnh nhất gần cổng đích.",
                        GuideFocusTarget.None
                    ),
                    new DialogueLine(
                        "Cẩn thận: tháp sẽ bị ĐÓNG BĂNG từng cái một và bắn rất chậm! Thấy tháp đóng băng thì CHẠM liên tục vào nó để phá băng, phá xong tháp còn bắn nhanh hơn một lúc.",
                        GuideFocusTarget.None
                    ),
                };
            }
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
                            "Mỗi màn có 3 ĐỢT quái. Quái lọt qua cổng thì mất 1 MẠNG (thành có 3 mạng). Hạ Trùm ở ĐỢT 3 là qua màn, hẹn gặp lại trong cái hố tiếp theo!",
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
                            "Thảo Nguyên Vàng! Ba con đường, ba hướng quái, ta nghe thấy tiếng gào khóc đòi kem từ xa. Đặt tháp chặn các ngả và canh cờ đích nhé!",
                            GuideFocusTarget.MapCenter
                        ),
                    };

                case 3:
                    return new[]
                    {
                        new DialogueLine(
                            "Đồng lúa vàng! Có tiếng hát vang vọng từ xa, quái nghe xong chạy tới nườm nượp. Ghép tháp lên cao rồi canh cờ đích nhé!",
                            GuideFocusTarget.MapCenter
                        ),
                    };

                case 4:
                    return new[]
                    {
                        new DialogueLine(
                            "Hồ xanh yên bình, nhưng quái ở đây giáp dày vì đã được tăng ca. Mở rương ở CỬA HÀNG, gắn hoặc GHÉP Rune trong TƯỚNG để mạnh thêm. Đừng keo kiệt như Sylva!",
                            GuideFocusTarget.MapCenter
                        ),
                    };

                default:
                    return new[]
                    {
                        new DialogueLine(
                            "Đồi cỏ hoa, cửa ngõ của hang ổ Chúa Quỷ! Phía trước là những trận đánh khó hơn. Dùng kỹ năng Tướng đánh Trùm và đừng để quái lọt quá 3 lần!",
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
                    return "Tháp sẽ tự sinh ra ở một ô trống ngẫu nhiên trên bàn. Chờ một chút để có hai tháp cùng cấp nhé!";
                case 2:
                    return "Hai tháp đang nhấp nháy: kéo tháp này thả lên tháp kia để ghép thành tháp mạnh hơn.";
                case 3:
                    return drawerOpen
                        ? "Bấm nút MUA ở hàng TỰ ĐỘNG GHÉP. Ta tặng bạn đủ vàng rồi, tháp sẽ tự ghép giúp bạn."
                        : "Thành thất thủ rồi! Đừng nản, dùng vàng để mạnh lên. Bấm NÂNG CẤP để mở bảng nâng cấp.";
                case 4:
                    return heroCommandMode
                        ? "Giờ chạm xuống con đường, Tướng sẽ chạy tới đó để đánh quái và nhặt Gem."
                        : "Sang Màn 2 rồi, ta có thêm người giúp! Tướng đã sẵn sàng: bấm chân dung Tướng để chọn, rồi chạm xuống đường để ra lệnh.";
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
                case 0: return "Ái da! Thành thất thủ rồi. Không sao, cày thêm vàng, NÂNG CẤP rồi ta quay lại mạnh hơn!";
                case 1: return "Quái đông như bán hạ giá! Hãy ghép tháp lên cao hơn và nhớ NÂNG CẤP thêm trước khi đánh lại.";
                default: return "Thua là mẹ thành công (nghe nói thế). Có vàng là NÂNG CẤP ngay, rồi chúng ta chiến tiếp!";
            }
        }

        /// <summary>Loi canh bao khi Trum xuat hien o Dot 10 cua tung Map (dung theo Trum trong art).</summary>
        public static DialogueLine[] GetBossWarningDialogue(int mapId)
        {
            if (mapId >= 16)
            {
                return new[]
                {
                    new DialogueLine(
                        "TRÙM NÚI LỬA XUẤT HIỆN! Hắn phun lửa, rất trâu. Dồn kỹ năng Tướng vào hắn trước khi hắn tới cờ!",
                        GuideFocusTarget.SkillButtons
                    ),
                };
            }
            if (mapId >= 11)
            {
                return new[]
                {
                    new DialogueLine(
                        "TRÙM SA MẠC XUẤT HIỆN! Hắn khổng lồ và bền bỉ. Dồn kỹ năng Tướng vào hắn trước khi hắn tới cổng!",
                        GuideFocusTarget.SkillButtons
                    ),
                };
            }
            if (mapId >= 6)
            {
                return new[]
                {
                    new DialogueLine(
                        "TRÙM VÙNG BĂNG XUẤT HIỆN! Hắn mạnh hơn cả lần trước. Dồn kỹ năng Tướng vào hắn và đừng để hắn tới cổng!",
                        GuideFocusTarget.SkillButtons
                    ),
                };
            }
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
                            "Tướng Giáp Đỏ đã tới, vừa khóc vừa đập! Dồn kỹ năng Tướng và tháp mạnh nhất vào hắn!",
                            GuideFocusTarget.MapCenter
                        ),
                    };
                case 3:
                    return new[]
                    {
                        new DialogueLine(
                            "Quái Tuyết Khổng Lồ lên sân khấu! Dồn hết sức vào hắn, và ai nhét bông ra đây cho Sylva với!",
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

        /// <summary>Huong dan dung KY NANG: hien 1 lan ngay khi nguoi choi mo duoc ky nang chu dong dau tien.</summary>
        public static DialogueLine[] GetSkillUseGuideDialogue()
        {
            return new[]
            {
                new DialogueLine(
                    "Chúc mừng, KỸ NĂNG chủ động đã mở! Khi vòng năng lượng quanh nút kỹ năng đầy, bấm vào đây để Tướng tung chiêu mạnh vào đám quái.",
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
                    "Đây là bảng NÂNG CẤP! Dùng Vàng để sinh tháp nhanh hơn, tăng sát thương tháp và mở TỰ GHÉP. Bấm tab CỔ VẬT bên cạnh để tăng sức mạnh vĩnh viễn cho tháp bằng Kim Cương và Gem Tím.",
                    GuideFocusTarget.None
                ),
            };
        }

        /// <summary>Huong dan lan dau mo popup TUONG (Ky nang, Rune, Trang phuc, Chi so).</summary>
        public static DialogueLine[] GetHeroPopupGuideDialogue()
        {
            return new[]
            {
                new DialogueLine("Đây là 4 Tướng của bạn. Bấm vào chân dung để xem từng Tướng.", GuideFocusTarget.None),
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
