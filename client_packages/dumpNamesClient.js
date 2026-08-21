let streets = {};  // { "hash": "name" }
let areas = {};    // { "CODE": "name" }

let points = [];
let idx = 0;
let running = false;

function buildPoints() {
    const STEP = 120; // шаг сетки
    for (let x = -5000; x <= 5000; x += STEP) {
        for (let y = -6000; y <= 9000; y += STEP) {
            points.push([x, y, 30]);
        }
    }
}

mp.events.add("dumpnamesStart", () => {
    if (running) {
        mp.gui.chat.push("~r~Сбор уже идёт");
        return;
    }
    streets = {};
    areas = {};
    points = [];
    buildPoints();
    idx = 0;
    running = true;
    mp.gui.chat.push(`~g~Начат сбор, точек: ${points.length}`);
});

mp.events.add("render", () => {
    if (!running) return;

    const BATCH = 200; // сколько точек проверяем за кадр
    for (let i = 0; i < BATCH && idx < points.length; i++, idx++) {
        const [x, y, z] = points[idx];

        // Улицы
        const st = mp.game.pathfind.getStreetNameAtCoord(x, y, z, 0, 0);
        const hash = st.streetName.toString(); // ключ всегда строкой
        const name = mp.game.ui.getStreetNameFromHashKey(st.streetName);
        if (name && name.length) streets[hash] = name;

        // Районы
        const code = mp.game.zone.getNameOfZone(x, y, z);
        const label = mp.game.ui.getLabelText(code);
        if (label && label.length) areas[code] = label;
    }

    if (idx >= points.length) {
        running = false;
        const out = { streets, areas };
        mp.events.callRemote("dumpNamesSave", JSON.stringify(out));
        mp.gui.chat.push("~g~Готово, файл сохранён на сервере!");
    }
});
