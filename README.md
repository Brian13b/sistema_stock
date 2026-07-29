# Sistema de Gestión y Punto de Venta (POS)

Un sistema integral de gestión de stock, ventas y cuentas corrientes desarrollado para comercio minorista. Diseñado con una arquitectura limpia en capas, enfocado en el alto rendimiento y la facilidad de mantenimiento.

---

## 📸 Vistas del Sistema

*(Agregá tus capturas de pantalla en una carpeta llamada `assets` y actualizá estos enlaces)*

![Punto de Venta](assets/pos.png)
> **Punto de Venta:** Interfaz ágil para facturación rápida, validación estricta de stock y soporte para carrito de compras.

![Ventas](assets/ventas.png)
> **Ventas:** Historial completo de ventas, con soporte para cancelaciones y devoluciones parciales de mercadería.

![Gestión de Stock](assets/stock.png)
> **Inventario:** Control detallado de productos, precios de costo vs. venta y reposición inteligente.

![Dashboard Gerencial](assets/caja.png)
> **Dashboard y Caja:** Cierre de caja diario y métricas históricas de negocio (Capital Inmovilizado, Valor de Venta Latente e Ingresos Totales).

![Gestión de Clientes](assets/clientes.png)
> **Clientes:** Registro y gestión de información de clientes, historial de compras y seguimiento de cuentas corrientes.

---

## 🚀 Características Principales

*   **Punto de Venta (POS):** Interfaz ágil para facturación rápida, manejo de carrito en memoria, validación estricta de stock y soporte para ventas de "Consumidor Final" o clientes registrados.
*   **Gestión de Inventario:** Control de stock, precios de costo, precios de venta y cálculo de rentabilidad.
*   **Cuentas Corrientes:** Seguimiento de deudas por cliente, registro de pagos (efectivo/transferencia) y cobro parcial o total.
*   **Historial y Devoluciones:** Trazabilidad completa de ventas. Soporte para cancelación total de tickets y devoluciones parciales de mercadería con reposición automática de stock y ajuste de caja.
*   **Dashboard Gerencial y Caja Diaria:** Cierre de caja diario detallado por método de pago y métricas históricas de negocio (Capital Inmovilizado, Valor de Venta Latente e Ingresos Totales).
*   **UI/UX Moderna:** Motor de renderizado visual (`TemaVisual`) para transformar los controles estándar de WinForms en una interfaz *Flat* moderna e intuitiva.

---

## 🛠️ Stack Tecnológico y Arquitectura

El proyecto está construido bajo los principios de separación de responsabilidades y Clean Architecture:

*   **Lenguaje/Framework:** C#, .NET
*   **Frontend:** Windows Forms (WinForms)
*   **Base de Datos:** SQLite (Local, autogenerada).
*   **ORM:** Dapper (Micro-ORM elegido por su velocidad y control directo sobre SQL).
*   **Patrones de Diseño:**
    *   *Repository Pattern:* Abstracción de la capa de datos.
    *   *Dependency Injection:* Contenedor de servicios integrado de .NET.
    *   *N-Tier Architecture:* Separación estricta entre Presentación, Servicios (API), Dominio e Infraestructura.

---

## ⚙️ Estructura del Proyecto

*   `SistemaStock.Domain`: Entidades core del negocio y contratos (Interfaces).
*   `SistemaStock.Infrastructure`: Implementación de repositorios con Dapper, factoría de conexión SQLite y migraciones de esquema en caliente.
*   `SistemaStock.Api` (Services): Lógica de negocio pura, validaciones y orquestación.
*   `SistemaStock.Presentation`: Formularios interactivos, inyección de dependencias y Helpers visuales.

---

## 📦 Instalación y Despliegue

El sistema está diseñado para ser *Portable* (Self-contained). No requiere instalación de bases de datos externas ni frameworks adicionales en la PC del cliente.

1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/Brian13b/SistemaStock.git](https://github.com/Brian13b/SistemaStock.git)
   ```
2. Publicar como archivo único:
   ```bash
   dotnet publish -c Release -r win-x86 --self-contained true -p:PublishSingleFile=true
   ```

---

🚀 **Un producto diseñado y desarrollado por GB Soluciones Digitales**
👨‍💻 **Autor:** Brian Nicolas Battauz | *Backend & Frontend Developer*