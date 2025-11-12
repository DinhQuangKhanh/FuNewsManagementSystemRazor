$(() => {
    // Kết nối SignalR
    var connection = new signalR.HubConnectionBuilder().withUrl("/signalRServer").build();

    connection.start().then(() => {
        console.log("✅ SignalR đã kết nối.");
    }).catch(err => console.error("❌ Lỗi kết nối SignalR:", err));

});