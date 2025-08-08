const connection = new signalR.HubConnectionBuilder()
    .withUrl("/data")
    .build();

connection.on("Notification", function (registro) {
    const fila = `
                    <tr>
                         <td>${registro.id}</td>
                         <td>${registro.message}</td>
                         <td>${registro.timeStamp}</td>
                    </tr>`;
    document.querySelector("#tablaRegistros tbody").insertAdjacentHTML("afterbegin", fila);
});

connection.start()
    .then(() => console.log("Conectado a SignalR"))
    .catch(err => console.error(err.toString()));