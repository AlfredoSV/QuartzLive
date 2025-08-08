# Ejemplo de Quartz.NET con SignalR para Actualización en Tiempo Real

Este proyecto es un ejemplo práctico de cómo integrar **Quartz.NET** con **SignalR** en una aplicación .NET para ejecutar procesos programados que, al realizar cambios en la base de datos, notifiquen en tiempo real a un cliente (front-end).

## 📋 Descripción

El objetivo principal es mostrar cómo:
1. Configurar un **job** en **Quartz.NET** que se ejecute periódicamente.
2. Notificar de los cambios o actualizaciones en la base de datos.
3. Usar **SignalR** para enviar notificaciones en tiempo real al **front-end**.
4. Refrescar automáticamente la información mostrada al usuario cuando ocurre una actualización.

## 🛠 Tecnologías usadas

- **.NET 8**
- **Quartz.NET**
- **SignalR**
- **MVC**
- **SQL Server**

## ⚙️ Flujo de funcionamiento

1. **Quartz.NET** programa un job que se ejecuta cada cierto intervalo (ej: cada 30 segundos).
2. El job cactualiza en la base de datos y notifica a al hub sobre los cambios.
3. Si hay cambios, **SignalR** envía un mensaje al/los cliente(s) conectados.
4. El frontend actualiza la vista automáticamente.
