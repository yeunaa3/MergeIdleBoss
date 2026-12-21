const fs = require('fs');
const p = 'D:/MergeIdleBoss/Assets/Script/MergeBoss/Core/StoryScript.cs';
let s = fs.readFileSync(p, 'utf8');
function rep(a, b) { if (!s.includes(a)) throw new Error('missing: ' + a.slice(0, 60)); s = s.replace(a, b); }

// --- Map 2..5 (dong co): bo noi dung co che cu ---
rep('"Vì mất Mặt Trời nên... thảo nguyên lại nóng? Không ai hiểu, nhưng Tướng Giáp Đỏ thì hiểu: mặc bộ giáp dày giữa trời nóng, cuốn kem của hắn tan chảy mất nên hắn nổi điên! Đã thế còn kéo cả đàn quái xuống ba con đường đất đòi bồi thường.",\n                "MẸO: Đặt tháp mạnh nhất lên Ô MẶT TRỜI đang phát sáng để bắn nhanh gấp đôi."',
    '"Vì mất Mặt Trời nên... thảo nguyên lại nóng? Không ai hiểu, nhưng Tướng Giáp Đỏ thì hiểu: mặc bộ giáp dày giữa trời nóng, cuốn kem của hắn tan chảy mất nên hắn nổi điên! Đã thế còn kéo cả đàn quái xuống đòi bồi thường.",\n                "MẸO: Đặt tháp mạnh nhất gần cờ đích, và nhớ nâng cấp đều tay."');
rep('"Ở đây Quái Tuyết Khổng Lồ đang tự xưng là \\"idol số một Eldoria\\"! Hắn bắt mọi người nghe hát (thực ra là gào) và đóng băng bất kỳ ai che tai. Sylva đang nắm chặt cái cung — vì cô ghét tiếng ồn hơn cả ghét mất một mũi tên.",\n                "MẸO: Tháp bị đóng băng thì chạm vào để phá. Phá xong tháp bắn nhanh hơn một lúc."',
    '"Cánh đồng lúa chín vàng, nhưng Quái Khổng Lồ đang tự xưng là \\"idol số một Eldoria\\"! Hắn bắt mọi người nghe hát (thực ra là gào) khiến cả đàn quái hào hứng chạy tới. Sylva đang nắm chặt cái cung — vì cô ghét tiếng ồn hơn cả ghét mất một mũi tên.",\n                "MẸO: Ghép tháp lên cấp cao đều tay, tháp cao bắn xa và đau hơn."');
rep('"MẸO: Mở rương ở CỬA HÀNG, gắn hoặc ghép Rune trong TƯỚNG để xuyên giáp quái."', '"MẸO: Mở rương ở CỬA HÀNG, gắn hoặc ghép Rune trong TƯỚNG để mạnh hơn."');
rep('"Cuối cùng cũng tới hang ổ kẻ trộm! Chúa Quỷ Núi Lửa sợ ma, sợ bóng tối nên đã ăn cắp cả Mặt Trời về làm... đèn ngủ. Hắn đang ôm gối ngồi sau hai cổng dung nham, tay cầm đại báo tống. Hạ hắn và lấy Mặt Trời về trước khi cả vương quốc mọc nấm!",\n                "MẸO: Bắn liên tục làm tháp nóng lên. Chạm tháp đang bốc khói để tưới nước hạ nhiệt."',
    '"Cuối cùng cũng tới gần hang ổ kẻ trộm! Chúa Quỷ Núi Lửa sợ ma, sợ bóng tối nên đã ăn cắp cả Mặt Trời về làm... đèn ngủ. Hạ đám quái canh cổng và lấy Mặt Trời về trước khi cả vương quốc mọc nấm!",\n                "MẸO: Dùng kỹ năng Tướng để đánh Trùm, và đừng để quái lọt quá 3 lần."');

// --- Loi thoai dau man (case 2..5 + default) ---
const iStart = s.indexOf('                case 2:\n                    return new[]\n                    {\n                        new DialogueLine(\n                            "Thảo Nguyên Vàng!');
const iEnd = s.indexOf('        /// <summary>\n        /// Bai huong dan TAN TAY 7 buoc');
if (iStart < 0 || iEnd < 0) throw new Error('intro block');
const simple = (txt) => `                    return new[]\n                    {\n                        new DialogueLine(\n                            "${txt}",\n                            GuideFocusTarget.MapCenter\n                        ),\n                    };\n`;
const block =
`                case 2:\n` + simple('Thảo Nguyên Vàng! Ba con đường, ba hướng quái, ta nghe thấy tiếng gào khóc đòi kem từ xa. Đặt tháp chặn các ngả và canh cờ đích nhé!') + `\n` +
`                case 3:\n` + simple('Đồng lúa vàng! Có tiếng hát vang vọng từ xa, quái nghe xong chạy tới nườm nượp. Ghép tháp lên cao rồi canh cờ đích nhé!') + `\n` +
`                case 4:\n` + simple('Hồ xanh yên bình, nhưng quái ở đây giáp dày vì đã được tăng ca. Mở rương ở CỬA HÀNG, gắn hoặc GHÉP Rune trong TƯỚNG để mạnh thêm. Đừng keo kiệt như Sylva!') + `\n` +
`                default:\n` + simple('Đồi cỏ hoa, cửa ngõ của hang ổ Chúa Quỷ! Phía trước là những trận đánh khó hơn. Dùng kỹ năng Tướng đánh Trùm và đừng để quái lọt quá 3 lần!') +
`            }\n        }\n\n`;
s = s.slice(0, iStart) + block + s.slice(iEnd);

// --- Co che theo chu de ---
rep('"Vùng băng! Đường đi vừa là đá vừa là băng, quái trượt nhanh hơn bạn nghĩ. Có " + GameBalance.MapSlotCount(mapId) + " ô đất, hãy đặt tháp mạnh nhất gần cổng đích.",\n                        GuideFocusTarget.None\n                    ),',
    '"Vùng băng! Đường đi vừa là đá vừa là băng, quái trượt nhanh hơn bạn nghĩ. Có " + GameBalance.MapSlotCount(mapId) + " ô đất, hãy đặt tháp mạnh nhất gần cổng đích.",\n                        GuideFocusTarget.None\n                    ),\n                    new DialogueLine(\n                        "Cẩn thận: tháp sẽ bị ĐÓNG BĂNG từng cái một và bắn rất chậm! Thấy tháp đóng băng thì CHẠM liên tục vào nó để phá băng, phá xong tháp còn bắn nhanh hơn một lúc.",\n                        GuideFocusTarget.None\n                    ),');
rep('"Sa mạc! Cát nóng, đường đi quanh co. Có " + GameBalance.MapSlotCount(mapId) + " ô đất, đặt tháp mạnh nhất gần cổng đích rồi nhớ đừng để quái qua vạch.",\n                        GuideFocusTarget.None\n                    ),',
    '"Sa mạc! Cát nóng, đường đi quanh co. Có " + GameBalance.MapSlotCount(mapId) + " ô đất, đặt tháp mạnh nhất gần cổng đích rồi nhớ đừng để quái qua vạch.",\n                        GuideFocusTarget.None\n                    ),\n                    new DialogueLine(\n                        "Mẹo hay: ô MẶT TRỜI phát sáng luôn đổi chỗ. Kéo tháp mạnh nhất vào đó để bắn nhanh gấp RƯỠI (x1.5)!",\n                        GuideFocusTarget.None\n                    ),');
rep('"Núi lửa! Dung nham sôi ngay sát đường đi. Có " + GameBalance.MapSlotCount(mapId) + " ô đất, đặt tháp mạnh nhất gần cờ đích và đừng để quái qua vạch.",\n                        GuideFocusTarget.None\n                    ),',
    '"Núi lửa! Dung nham sôi ngay sát đường đi. Có " + GameBalance.MapSlotCount(mapId) + " ô đất, đặt tháp mạnh nhất gần cờ đích và đừng để quái qua vạch.",\n                        GuideFocusTarget.None\n                    ),\n                    new DialogueLine(\n                        "Nóng quá! Tháp bắn liên tục sẽ QUÁ NHIỆT và bắn chậm hẳn. Khi tháp bốc khói, CHẠM vào để tưới nước hạ nhiệt nhé!",\n                        GuideFocusTarget.None\n                    ),');
rep('bắn nhanh gấp đôi! Kéo tháp mạnh nhất vào đó nhé.', 'bắn nhanh gấp rưỡi (x1.5)! Kéo tháp mạnh nhất vào đó nhé.');
fs.writeFileSync(p, s);
console.log('ok');
