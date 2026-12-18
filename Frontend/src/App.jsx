
import {
  BrowserRouter,
  Routes,
  Route,
  Navigate
} from "react-router-dom";

import ProtectedRoute from "./Components/ProtectedRoute";

import Login from "./Components/Login/Login"; 
import GuestHome from "./Components/Home Page/GuestHome";
import AdminHome from "./Components/Home Page/AdminHome";
import CustomerHome from "./Components/Home Page/CustomerHome";
import FindDoctors from "./Components/Home Page/FindDoctors";
import BookAppointment from "./Components/Home Page/BookAppointment";

import "./App.css";

function App() {
  return (
    <BrowserRouter>
      <Routes>

        {/* Login */}
        <Route path="/" element={<Login />} />

    
      <Route
    path="/book-appointment"
    element={<BookAppointment />}
/>

        {/* Guest Home */}
        <Route path="/home" element={<GuestHome />} />

        {/* Admin Home */}
        <Route
          path="/admin-home"
          element={
            <ProtectedRoute role="Admin">
              <AdminHome />
            </ProtectedRoute>
          }
        />

        {/* Customer Dashboard */}
        <Route
          path="/customer-home"
          element={
            <ProtectedRoute role="Customer">
              <CustomerHome />
            </ProtectedRoute>
          }
        />

        {/* Customer Find Doctors */}
        <Route
          path="/customer/find-doctors"
          element={
            <ProtectedRoute role="Customer">
              <FindDoctors />
            </ProtectedRoute>
          }
        />

        {/* Invalid URL */}
        <Route
          path="*"
          element={<Navigate to="/home" replace />}
        />

      </Routes>
    </BrowserRouter>
  );
}

export default App;
