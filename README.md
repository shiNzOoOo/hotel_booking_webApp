# Hotel Booking Platform

A premium, full-stack hotel booking application built with modern web technologies. This project features a robust .NET 10 backend following Clean Architecture principles and a stunning, high-performance Angular 21 frontend styled with Tailwind CSS.

## 🚀 Tech Stack

### Backend
- **Core**: .NET 10 (C#)
- **Database**: MySQL
- **ORM**: Entity Framework Core
- **Architecture**: Clean Architecture (API, Application, Domain, Infrastructure)
- **Security**: JWT Authentication, JWT-based Login/Register

### Frontend
- **Framework**: Angular 21
- **Styling**: Tailwind CSS
- **Design**: Premium "Editorial Concierge" UI (Glassmorphism, Vibrant Palettes)
- **Routing**: Angular Router with standalone component architecture

---

## 📂 Project Structure

```text
HotelBookingSolution/
├── src/
│   ├── HotelBooking.API/            # Web API Controllers & Configuration
│   ├── HotelBooking.Application/    # Business Logic & Service Interfaces
│   ├── HotelBooking.Domain/         # Domain Models & Entities
│   ├── HotelBooking.Infrastructure/ # Data Access, DbContext & External Services
│   └── hotel-booking-app/           # Angular Frontend Application
├── tests/                           # Unit & Integration Tests
└── HotelBookingSolution.slnx       # Solution File
```

---

## ⚙️ Setup & Installation

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/) (Latest LTS)
- [MySQL Server](https://www.mysql.com/)

### Backend Setup
1. **Configure Database**: 
   Update the connection string in `src/HotelBooking.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=hotelbooking2;User=root;Password=YOUR_PASSWORD;"
   }
   ```
2. **Apply Migrations**:
   Run the following command in the root directory:
   ```bash
   dotnet ef database update --project src/HotelBooking.Infrastructure --startup-project src/HotelBooking.API
   ```
3. **Run the API**:
   ```bash
   dotnet run --project src/HotelBooking.API
   ```

### Frontend Setup
1. **Install Dependencies**:
   Navigate to the frontend directory:
   ```bash
   cd src/hotel-booking-app
   npm install
   ```
2. **Run the Application**:
   ```bash
   npm start
   ```
   The app will be available at `http://localhost:4200`.

---

## ✨ Features

- **User Authentication**: Secure Login and Registration flow integrated with JWT.
- **Hotel Search**: Modern search interface for browsing premium properties.
- **Smart Booking**: Smooth reservation flow with status tracking.
- **Responsive Design**: Fully optimized for Desktop, Tablet, and Mobile devices.
- **Premium UI**: Custom animations and a refined editorial aesthetic.

---

## 🛠️ API Integration

The frontend communicates with the backend via the `AuthService`. The API Base URL is configured in `src/app/core/services/auth.ts`.

- **Auth Endpoints**: `http://localhost:5261/api/Auth`
- **Hotel Endpoints**: (Planned) `http://localhost:5261/api/Hotels`

---

## 📄 License

This project is for demonstration purposes.
