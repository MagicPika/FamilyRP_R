let govMenuBrowser = null;

// Открытие меню
mp.events.add("showGovMenu", () => {
    if (govMenuBrowser === null) {
        govMenuBrowser = mp.browsers.new("package://cef/AdminMenu/govMenu.html");
        mp.gui.cursor.show(true, true);
        mp.gui.chat.activate(false);

        // Запрашиваем данные фракции
        mp.events.callRemote("requestGovData");
    }
});

// Закрытие меню
mp.events.add("closeGovMenu", () => {
    if (govMenuBrowser !== null) {
        govMenuBrowser.destroy();
        govMenuBrowser = null;
        mp.gui.cursor.show(false, false);
        mp.gui.chat.activate(true);
    }
});

// Отправка сообщения на сервер
mp.events.add("submitGovMessage", (msg1, msg2) => {
    mp.events.callRemote("sendGovMessage", msg1, msg2);
    mp.events.call("closeGovMenu");
});

// Получение и отображение сообщений в чате
mp.events.add("submitGovMessage", (message, iconPath) => {
    const chatMessage = `
        <div style="display:flex; align-items:flex-start; margin-bottom:2px;">
            <img src="${iconPath}" width="24" height="24" style="margin-right:6px;"/>
            <div style="white-space: pre-line;">${message}</div>
        </div>
    `;
    mp.gui.chat.push(chatMessage);
});
