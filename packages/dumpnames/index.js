const fs = require('fs');
const path = require('path');

mp.events.addCommand("dumpnames", (player) => {
    player.call("dumpnamesStart"); // отправляем событие клиенту
});

mp.events.add('dumpNamesSave', (player, json) => {
    try {
        const dir = path.join(__dirname, 'dumpnames', 'out');
        if (!fs.existsSync(dir)) fs.mkdirSync(dir, { recursive: true });
        const file = path.join(dir, 'gta5_names_dump1.json');
        fs.writeFileSync(file, json, 'utf8');
        player.outputChatBox('!{00FF00}Сохранено: packages/dumpnames/out/gta5_names_dump1.json');
    } catch (e) {
        player.outputChatBox('!{FF0000}Ошибка сохранения: ' + e.message);
    }
});
