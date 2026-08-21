const WIPER_SPEED = 2.2; // скорость движения
const WIPER_ANGLE = 0.7; // максимальный угол отклонения
const UPDATE_INTERVAL = 16; // 60 FPS

let wipersActive = false;
let currentAngle = 0;
let direction = 1;
let wiperBones = {};

mp.keys.bind(0x4B, true, function () { // клавиша K
    if (!mp.players.local.isInAnyVehicle(false)) return;
    const veh = mp.players.local.vehicle;
    if (!veh) return;

    wipersActive = !veh.getVariable('wipersActive');
    mp.events.callRemote("server:wipers:toggle", veh.remoteId, wipersActive);
});

mp.events.add("client:wipers:setState", (vehRemoteId, state) => {
    const veh = mp.vehicles.atRemoteId(vehRemoteId);
    if (veh) {
        veh.setVariable("wipersActive", state);
        if (state) {
            initWipers(veh);
        } else {
            stopWipers(veh);
        }
    }
});

function initWipers(vehicle) {
    if (!vehicle || wiperBones[vehicle.remoteId]) return;

    const leftBone = mp.game.entity.getEntityBoneIndexByName(vehicle.handle, "wiper_l");
    const rightBone = mp.game.entity.getEntityBoneIndexByName(vehicle.handle, "wiper_r");

    if (leftBone === -1 && rightBone === -1) return;

    wiperBones[vehicle.remoteId] = {
        vehicle,
        leftBone,
        rightBone,
        angle: 0,
        dir: 1,
    };
}

function stopWipers(vehicle) {
    if (wiperBones[vehicle.remoteId]) {
        delete wiperBones[vehicle.remoteId];
    }
}

// Основной цикл анимации
mp.events.add("render", () => {
    const now = Date.now();
    Object.values(wiperBones).forEach(data => {
        if (!data.vehicle.doesExist()) return;

        data.angle += data.dir * (WIPER_SPEED / 100);
        if (data.angle >= WIPER_ANGLE || data.angle <= -WIPER_ANGLE) {
            data.dir *= -1;
        }

        const rotation = data.angle * 57.3; // радианы в градусы
        const axis = [1, 0, 0]; // ось вращения дворников

        if (data.leftBone !== -1) {
            mp.game.invoke("0xDF942BEB", data.vehicle.handle, data.leftBone, rotation, axis[0], axis[1], axis[2], true);
        }
        if (data.rightBone !== -1) {
            mp.game.invoke("0xDF942BEB", data.vehicle.handle, data.rightBone, rotation, axis[0], axis[1], axis[2], true);
        }
    });
});
