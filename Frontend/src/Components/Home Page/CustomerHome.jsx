
// // import { useState } from "react";
// // import { useNavigate } from "react-router-dom";
// // import axios from "axios";

// // import {
// //   Activity,
// //   LayoutDashboard,
// //   CalendarDays,
// //   Stethoscope,
// //   FileText,
// //   UserRound,
// //   Settings,
// //   LogOut,
// //   Bell,
// //   Search,
// //   Menu,
// //   X,
// //   Clock,
// //   ArrowRight,
// //   Plus,
// //   Heart,
// //   ShieldCheck
// // } from "lucide-react";

// // import "./CustomerHome.css";

// // const API = "https://localhost:7117/api";

// // function CustomerHome() {

// //   const navigate = useNavigate();

// //   const [sidebarOpen, setSidebarOpen] = useState(false);
// //   const [loading, setLoading] = useState(false);

// //   // Appointment states
// //   const [appointments, setAppointments] = useState([]);
// //   const [appointmentLoading, setAppointmentLoading] = useState(false);
// //   const [appointmentError, setAppointmentError] = useState("");
// //   const [showAppointments, setShowAppointments] = useState(false);

// //   const user = JSON.parse(
// //     sessionStorage.getItem("user") || "null"
// //   );

// //   // Logged-in customer ID
// //   const patientId =
// //     sessionStorage.getItem("patientId") ||
// //     user?.patientId;

// //   // Dashboard API
// //   const getDashboard = async () => {
// //     try {
// //       setLoading(true);

// //       const token = sessionStorage.getItem("token");

// //       const response = await axios.get(
// //         `${API}/Customer/dashboard`,
// //         {
// //           headers: {
// //             Authorization: `Bearer ${token}`
// //           }
// //         }
// //       );

// //       alert(response.data.message);

// //     } catch (error) {
// //       console.error(error);
// //       alert("Unauthorized access");

// //     } finally {
// //       setLoading(false);
// //     }
// //   };

// //   // CUSTOMER APPOINTMENT API
// //   const getAppointments = async () => {

// //     try {

// //       if (!patientId) {
// //         setAppointmentError(
// //           "Customer ID not found. Please login again."
// //         );
// //         setShowAppointments(true);
// //         return;
// //       }

// //       setShowAppointments(true);
// //       setSidebarOpen(false);
// //       setAppointmentLoading(true);
// //       setAppointmentError("");

// //       const token = sessionStorage.getItem("token");

// //       const response = await axios.get(
// //         `${API}/Appointment/${patientId}`,
// //         {
// //           headers: {
// //             Authorization: `Bearer ${token}`
// //           }
// //         }
// //       );

// //       console.log("Customer Appointment Data:", response.data);

// //       const result = response.data;

// //       let data = [];

// //       if (Array.isArray(result)) {
// //         data = result;
// //       }
// //       else if (Array.isArray(result?.data)) {
// //         data = result.data;
// //       }
// //       else if (Array.isArray(result?.$values)) {
// //         data = result.$values;
// //       }
// //       else if (Array.isArray(result?.appointments)) {
// //         data = result.appointments;
// //       }
// //       else if (result && typeof result === "object") {
// //         data = [result];
// //       }

// //       setAppointments(data);

// //     } catch (error) {

// //       console.error("Appointment API Error:", error);

// //       setAppointments([]);

// //       setAppointmentError(
// //         error.response?.data?.message ||
// //         error.message ||
// //         "Unable to fetch appointment data"
// //       );

// //     } finally {
// //       setAppointmentLoading(false);
// //     }
// //   };

// //   // Logout
// //   const logout = () => {
// //     sessionStorage.clear();
// //     navigate("/", { replace: true });
// //   };

// //   // Find Doctors
// //   const handleFindDoctors = () => {
// //     setSidebarOpen(false);
// //     navigate("/customer/find-doctors");
// //   };

// //   // Book Appointment
// //   const handleBookAppointment = () => {
// //     setSidebarOpen(false);
// //     navigate("/bookappoinment");
// //   };

// //   // Sidebar menu
// //   const menuItems = [
// //     { name: "Dashboard", icon: LayoutDashboard },
// //     { name: "Find Doctors", icon: Stethoscope },
// //     { name: "Appointments", icon: CalendarDays },
// //     { name: "Medical Records", icon: FileText },
// //     { name: "My Profile", icon: UserRound },
// //     { name: "Settings", icon: Settings }
// //   ];

// //   // Format table values
// //   const formatValue = (value) => {

// //     if (value === null || value === undefined || value === "") {
// //       return "-";
// //     }

// //     if (typeof value === "object") {
// //       return JSON.stringify(value);
// //     }

// //     return String(value);
// //   };

// //   // Appointment page
// //   const renderAppointments = () => {

// //     return (

// //       <div className="customer-card appointment-api-card">

// //         <div className="customer-card-heading">

// //           <div>
// //             <h3>My Appointments</h3>
// //             <p>Your personal appointment records</p>
// //           </div>

// //           <button
// //             className="customer-book-btn"
// //             onClick={getAppointments}
// //             disabled={appointmentLoading}
// //           >
// //             {appointmentLoading ? "Loading..." : "Refresh"}
// //           </button>

// //         </div>

// //         {appointmentLoading ? (

// //           <div className="appointment-message">
// //             Loading appointments...
// //           </div>

// //         ) : appointmentError ? (

// //           <div className="appointment-error">
// //             {String(appointmentError)}
// //           </div>

// //         ) : appointments.length === 0 ? (

// //           <div className="appointment-message">
// //             No appointments found for your account.
// //           </div>

// //         ) : (

// //           <div className="appointment-table-wrapper">

// //             <table className="appointment-api-table">

// //               <thead>
// //                 <tr>

// //                   {Object.keys(appointments[0]).map((key) => (

// //                     <th key={key}>
// //                       {key.replace(/([A-Z])/g, " $1")}
// //                     </th>

// //                   ))}

// //                 </tr>
// //               </thead>

// //               <tbody>

// //                 {appointments.map((item, index) => (

// //                   <tr key={index}>

// //                     {Object.keys(appointments[0]).map((key) => (

// //                       <td key={key}>
// //                         {formatValue(item[key])}
// //                       </td>

// //                     ))}

// //                   </tr>

// //                 ))}

// //               </tbody>

// //             </table>

// //           </div>

// //         )}

// //         <button
// //           className="appointment-back-btn"
// //           onClick={() => setShowAppointments(false)}
// //         >
// //           Back to Dashboard
// //         </button>

// //       </div>

// //     );
// //   };

// //   return (

// //     <div className="customer-layout">

// //       {/* SIDEBAR */}

// //       <aside className={`customer-sidebar ${sidebarOpen ? "sidebar-visible" : ""}`}>

// //         <div className="customer-logo">

// //           <div className="customer-logo-icon">
// //             <Activity size={25} />
// //           </div>

// //           <div>
// //             <h2>MediCare</h2>
// //             <span>Patient Portal</span>
// //           </div>

// //           <button
// //             className="customer-close"
// //             onClick={() => setSidebarOpen(false)}
// //           >
// //             <X />
// //           </button>

// //         </div>

// //         <p className="customer-menu-title">MENU</p>

// //         <nav className="customer-navigation">

// //           {menuItems.map((item) => {

// //             const Icon = item.icon;

// //             const selected = showAppointments
// //               ? item.name === "Appointments"
// //               : item.name === "Dashboard";

// //             return (

// //               <button
// //                 key={item.name}
// //                 className={`customer-menu-item ${selected ? "selected" : ""}`}

// //                 onClick={() => {

// //                   if (item.name === "Dashboard") {

// //                     setShowAppointments(false);
// //                     setSidebarOpen(false);

// //                   }
// //                   else if (item.name === "Find Doctors") {

// //                     handleFindDoctors();

// //                   }
// //                   else if (item.name === "Appointments") {

// //                     getAppointments();

// //                   }
// //                   else {

// //                     setSidebarOpen(false);
// //                     alert(`${item.name} feature coming soon`);

// //                   }

// //                 }}
// //               >

// //                 <Icon size={20} />
// //                 <span>{item.name}</span>

// //               </button>

// //             );

// //           })}

// //         </nav>

// //         <div className="customer-sidebar-bottom">

// //           <div className="customer-user-profile">

// //             <div className="customer-user-avatar">
// //               {(user?.username || "U").charAt(0).toUpperCase()}
// //             </div>

// //             <div>
// //               <h4>{user?.username || "Customer"}</h4>
// //               <span>Patient Account</span>
// //             </div>

// //           </div>

// //           <button className="customer-logout" onClick={logout}>
// //             <LogOut size={19} />
// //             Logout
// //           </button>

// //         </div>

// //       </aside>

// //       {/* MAIN SECTION */}

// //       <main className="customer-main">

// //         {/* NAVBAR */}

// //         <header className="customer-navbar">

// //           <div className="customer-nav-left">

// //             <button
// //               className="customer-mobile-menu"
// //               onClick={() => setSidebarOpen(true)}
// //             >
// //               <Menu />
// //             </button>

// //             <div>
// //               <h2>
// //                 {showAppointments ? "My Appointments" : "My Dashboard"}
// //               </h2>

// //               <p>Manage your healthcare journey</p>
// //             </div>

// //           </div>

// //           <div className="customer-nav-right">

// //             <div className="customer-search">
// //               <Search size={18} />
// //               <input placeholder="Search doctors..." />
// //             </div>

// //             <button className="customer-notification">
// //               <Bell size={21} />
// //               <span></span>
// //             </button>

// //             <div className="customer-navbar-avatar">
// //               {(user?.username || "U").charAt(0).toUpperCase()}
// //             </div>

// //           </div>

// //         </header>

// //         {/* CONTENT */}

// //         <section className="customer-content">

// //           {showAppointments ? (

// //             renderAppointments()

// //           ) : (

// //             <>

// //               {/* WELCOME */}

// //               <div className="customer-welcome">

// //                 <div>
// //                   <h1>
// //                     Hello, {user?.username || "Customer"}! 👋
// //                   </h1>

// //                   <p>
// //                     Take care of your health. We're here to help you.
// //                   </p>
// //                 </div>

// //                 <button
// //                   className="customer-book-btn"
// //                   onClick={handleBookAppointment}
// //                 >
// //                   <Plus size={19} />
// //                   Book Appointment
// //                 </button>

// //               </div>

// //               {/* BANNER */}

// //               <div className="health-banner">

// //                 <div className="health-banner-content">

// //                   <span className="banner-tag">
// //                     <Heart size={15} />
// //                     YOUR HEALTH MATTERS
// //                   </span>

// //                   <h2>
// //                     Your Health,<br />
// //                     Our Priority.
// //                   </h2>

// //                   <p>
// //                     Get connected with experienced doctors
// //                     and receive the best healthcare services.
// //                   </p>

// //                   <button onClick={handleFindDoctors}>
// //                     Find a Doctor
// //                     <ArrowRight size={18} />
// //                   </button>

// //                 </div>

// //                 <div className="health-banner-icon">
// //                   <Stethoscope size={125} strokeWidth={1.2} />
// //                   <div className="banner-circle"></div>
// //                 </div>

// //               </div>

// //               {/* STATISTICS */}

// //               <div className="customer-stats">

// //                 <div className="customer-stat-card">
// //                   <div className="customer-stat-icon blue-bg">
// //                     <CalendarDays />
// //                   </div>
// //                   <p>Total Appointments</p>
// //                   <h2>12</h2>
// //                   <span>Appointments booked</span>
// //                 </div>

// //                 <div className="customer-stat-card">
// //                   <div className="customer-stat-icon green-bg">
// //                     <ShieldCheck />
// //                   </div>
// //                   <p>Completed Visits</p>
// //                   <h2>08</h2>
// //                   <span>Successfully completed</span>
// //                 </div>

// //                 <div className="customer-stat-card">
// //                   <div className="customer-stat-icon purple-bg">
// //                     <Clock />
// //                   </div>
// //                   <p>Upcoming Visits</p>
// //                   <h2>02</h2>
// //                   <span>Scheduled appointments</span>
// //                 </div>

// //                 <div className="customer-stat-card">
// //                   <div className="customer-stat-icon orange-bg">
// //                     <FileText />
// //                   </div>
// //                   <p>Medical Records</p>
// //                   <h2>05</h2>
// //                   <span>Your health documents</span>
// //                 </div>

// //               </div>

// //               {/* DASHBOARD GRID */}

// //               <div className="customer-dashboard-grid">

// //                 {/* UPCOMING APPOINTMENT */}

// //                 <div className="customer-card">

// //                   <div className="customer-card-heading">

// //                     <div>
// //                       <h3>Upcoming Appointment</h3>
// //                       <p>Your next scheduled visit</p>
// //                     </div>

// //                     <span className="upcoming-label">
// //                       Upcoming
// //                     </span>

// //                   </div>

// //                   <div className="doctor-appointment">

// //                     <div className="doctor-avatar">
// //                       <Stethoscope size={27} />
// //                     </div>

// //                     <div className="doctor-details">
// //                       <h4>Dr. Sharma</h4>
// //                       <p>General Physician</p>
// //                     </div>

// //                   </div>

// //                   <div className="appointment-info">

// //                     <div>
// //                       <CalendarDays size={18} />
// //                       <span>Upcoming visit</span>
// //                     </div>

// //                     <div>
// //                       <Clock size={18} />
// //                       <span>Appointment time</span>
// //                     </div>

// //                   </div>

// //                   <div className="appointment-footer">

// //                     <span>View your appointment records</span>

// //                     <button onClick={getAppointments}>
// //                       View Details
// //                       <ArrowRight size={15} />
// //                     </button>

// //                   </div>

// //                 </div>

// //                 {/* QUICK ACCESS */}

// //                 <div className="customer-card">

// //                   <div className="customer-card-heading">
// //                     <div>
// //                       <h3>Quick Access</h3>
// //                       <p>Everything you need</p>
// //                     </div>
// //                   </div>

// //                   <div className="customer-quick-actions">

// //                     <button onClick={handleFindDoctors}>
// //                       <div className="quick-blue">
// //                         <Stethoscope />
// //                       </div>
// //                       <span>Find Doctors</span>
// //                       <ArrowRight size={17} />
// //                     </button>

// //                     <button onClick={getAppointments}>
// //                       <div className="quick-purple">
// //                         <CalendarDays />
// //                       </div>
// //                       <span>Appointments</span>
// //                       <ArrowRight size={17} />
// //                     </button>

// //                     <button onClick={() => alert("Medical records coming soon")}>
// //                       <div className="quick-purple">
// //                         <FileText />
// //                       </div>
// //                       <span>Medical Records</span>
// //                       <ArrowRight size={17} />
// //                     </button>

// //                     <button onClick={() => alert("Profile coming soon")}>
// //                       <div className="quick-green">
// //                         <UserRound />
// //                       </div>
// //                       <span>My Profile</span>
// //                       <ArrowRight size={17} />
// //                     </button>

// //                   </div>

// //                 </div>

// //               </div>

// //               {/* HEALTH TIPS */}

// //               <div className="health-tips">

// //                 <div className="health-tips-icon">
// //                   <ShieldCheck size={27} />
// //                 </div>

// //                 <div>
// //                   <h3>Stay Healthy, Stay Happy!</h3>

// //                   <p>
// //                     Remember to drink enough water, eat healthy food
// //                     and schedule regular health checkups.
// //                   </p>
// //                 </div>

// //               </div>

// //               {/* API TEST */}

// //               <div className="customer-api-test">

// //                 <div>
// //                   <h3>Account Security</h3>
// //                   <p>Verify your protected customer account access.</p>
// //                 </div>

// //                 <button
// //                   onClick={getDashboard}
// //                   disabled={loading}
// //                 >
// //                   {loading ? "Checking..." : "Test Protected API"}
// //                 </button>

// //               </div>

// //               <footer className="customer-footer">
// //                 © 2026 MediCare Clinic. All rights reserved.
// //               </footer>

// //             </>

// //           )}
// //         </section>

// //       </main>

// //       {/* MOBILE OVERLAY */}

// //       {sidebarOpen && (

// //         <div
// //           className="customer-overlay"
// //           onClick={() => setSidebarOpen(false)}
// //         />

// //       )}

// //     </div>

// //   );
// // }

// // export default CustomerHome;


// import { useState, useEffect } from "react";
// import axios from "axios";
// import { useNavigate } from "react-router-dom";

// import {
//     Activity,
//     LayoutDashboard,
//     CalendarDays,
//     Stethoscope,
//     FileText,
//     UserRound,
//     Settings,
//     LogOut,
//     Bell,
//     Search,
//     Menu,
//     X,
//     ArrowRight,
//     Plus,
//     Heart,
//     ShieldCheck
// } from "lucide-react";

// import "./CustomerHome.css";

// const API = "https://localhost:7117/api";

// function CustomerHome() {

//     const navigate = useNavigate();

//     const [sidebarOpen, setSidebarOpen] = useState(false);

//     const [user, setUser] = useState(
//         JSON.parse(sessionStorage.getItem("user") || "null")
//     );

//     const [patientId, setPatientId] = useState(
//         sessionStorage.getItem("patientId") ||
//         user?.patientId ||
//         ""
//     );

//     const [activePage, setActivePage] = useState("Dashboard");

//     // DOCTORS

//     const [doctors, setDoctors] = useState([]);

//     const [doctorLoading, setDoctorLoading] = useState(false);

//     const [doctorError, setDoctorError] = useState("");

//     // APPOINTMENTS

//     const [appointments, setAppointments] = useState([]);

//     const [appointmentLoading, setAppointmentLoading] = useState(false);

//     const [appointmentError, setAppointmentError] = useState("");

//     // =========================================
//     // GET DOCTORS
//     // =========================================

//     const getDoctors = async () => {

//         try {

//             setDoctorLoading(true);

//             setDoctorError("");

//             const response = await axios.get(
//                 `${API}/Doctor/getdata`
//             );

//             setDoctors(
//                 Array.isArray(response.data)
//                     ? response.data
//                     : []
//             );

//         } catch (error) {

//             console.error(error);

//             setDoctorError(
//                 "Unable to load doctors."
//             );

//         } finally {

//             setDoctorLoading(false);
//         }
//     };


//     // =========================================
//     // GET CURRENT CUSTOMER APPOINTMENTS
//     // =========================================

//     const getAppointments = async () => {

//         try {

//             setAppointmentLoading(true);

//             setAppointmentError("");

//             const token =
//                 sessionStorage.getItem("token");

//             if (!token) {

//                 navigate("/", { replace: true });

//                 return;
//             }

//             const response = await axios.get(
//                 `${API}/Appointment/my`,
//                 {
//                     headers: {
//                         Authorization: `Bearer ${token}`
//                     }
//                 }
//             );

//             console.log(
//                 "My Appointments:",
//                 response.data
//             );

//             setAppointments(
//                 Array.isArray(response.data)
//                     ? response.data
//                     : []
//             );

//         } catch (error) {

//             console.error(
//                 "Appointment Error:",
//                 error
//             );

//             setAppointments([]);

//             setAppointmentError(
//                 error.response?.data?.message ||
//                 "Unable to fetch appointments."
//             );

//             if (error.response?.status === 401) {

//                 sessionStorage.clear();

//                 navigate("/", { replace: true });
//             }

//         } finally {

//             setAppointmentLoading(false);
//         }
//     };


//     // =========================================
//     // INITIAL LOAD
//     // =========================================

//     useEffect(() => {

//         getDoctors();

//         getAppointments();

//     }, []);


//     // =========================================
//     // BOOK APPOINTMENT NAVIGATION
//     // =========================================

//     const handleBookAppointment = () => {

//         navigate("/bookappoinment");
//     };


//     // =========================================
//     // LOGOUT
//     // =========================================

//     const logout = () => {

//         sessionStorage.clear();

//         navigate("/", { replace: true });
//     };


//     // =========================================
//     // NAVIGATION
//     // =========================================

//     const handleNavigation = (page) => {

//         setActivePage(page);

//         setSidebarOpen(false);

//         if (page === "Appointments") {

//             getAppointments();
//         }

//         if (page === "Find Doctors") {

//             getDoctors();
//         }
//     };


//     // =========================================
//     // DOCTOR CARD
//     // =========================================

//     const renderDoctors = () => {

//         return (

//             <div className="customer-card doctors-section">

//                 <div className="customer-card-heading">

//                     <div>

//                         <h3>Our Doctors</h3>

//                         <p>
//                             Choose a doctor for consultation
//                         </p>

//                     </div>

//                     <button
//                         className="doctor-refresh-button"
//                         onClick={getDoctors}
//                     >
//                         Refresh
//                     </button>

//                 </div>


//                 {doctorLoading ? (

//                     <div className="doctor-loading">

//                         <Stethoscope size={30} />

//                         <p>Loading doctors...</p>

//                     </div>

//                 ) : doctorError ? (

//                     <div className="doctor-error">

//                         {doctorError}

//                         <button onClick={getDoctors}>
//                             Retry
//                         </button>

//                     </div>

//                 ) : doctors.length === 0 ? (

//                     <div className="doctor-empty">

//                         No doctors available.

//                     </div>

//                 ) : (

//                     <div className="doctors-grid">

//                         {doctors.map((doctor) => (

//                             <div
//                                 className="doctor-display-card"
//                                 key={doctor.id}
//                             >

//                                 <div className="doctor-display-top">

//                                     <div className="doctor-display-avatar">

//                                         <Stethoscope size={30} />

//                                     </div>

//                                     <span className="doctor-available">

//                                         Available

//                                     </span>

//                                 </div>


//                                 <h3>
//                                     {doctor.name}
//                                 </h3>

//                                 <p className="doctor-display-department">

//                                     {doctor.department}

//                                 </p>


//                                 <div className="doctor-display-id">

//                                     Doctor ID: {doctor.id}

//                                 </div>


//                                 <button
//                                     className="doctor-book-button"
//                                     onClick={handleBookAppointment}
//                                 >

//                                     Book Appointment

//                                     <ArrowRight size={17} />

//                                 </button>

//                             </div>

//                         ))}

//                     </div>

//                 )}

//             </div>

//         );
//     };


//     // =========================================
//     // APPOINTMENT TABLE
//     // =========================================

//     const renderAppointments = () => {

//         return (

//             <div className="customer-card">

//                 <div className="customer-card-heading">

//                     <div>

//                         <h3>My Appointments</h3>

//                         <p>
//                             Your appointment history
//                         </p>

//                     </div>


//                     <button
//                         className="doctor-refresh-button"
//                         onClick={getAppointments}
//                         disabled={appointmentLoading}
//                     >

//                         {appointmentLoading
//                             ? "Loading..."
//                             : "Refresh"
//                         }

//                     </button>

//                 </div>


//                 {appointmentLoading ? (

//                     <div className="doctor-loading">

//                         <p>
//                             Loading appointments...
//                         </p>

//                     </div>

//                 ) : appointmentError ? (

//                     <div className="appointment-error">

//                         {appointmentError}

//                     </div>

//                 ) : appointments.length === 0 ? (

//                     <div className="doctor-empty">

//                         <p>
//                             No appointments found.
//                         </p>

//                         <button
//                             className="customer-book-btn"
//                             onClick={handleBookAppointment}
//                         >

//                             Book Appointment

//                         </button>

//                     </div>

//                 ) : (

//                     <div className="appointment-table-wrapper">

//                         <table className="appointment-api-table">

//                             <thead>

//                                 <tr>

//                                     <th>
//                                         Appointment ID
//                                     </th>

//                                     <th>
//                                         Patient ID
//                                     </th>

//                                     <th>
//                                         Patient Name
//                                     </th>

//                                     <th>
//                                         Doctor ID
//                                     </th>

//                                     <th>
//                                         Doctor Name
//                                     </th>

//                                     <th>
//                                         Department
//                                     </th>

//                                     <th>
//                                         Date
//                                     </th>

//                                     <th>
//                                         Time
//                                     </th>

//                                     <th>
//                                         Status
//                                     </th>

//                                     <th>
//                                         Reason
//                                     </th>

//                                 </tr>

//                             </thead>


//                             <tbody>

//                                 {appointments.map(
//                                     (appointment, index) => (

//                                         <tr
//                                             key={
//                                                 appointment.appointmentId ??
//                                                 index
//                                             }
//                                         >

//                                             <td>
//                                                 {appointment.appointmentId}
//                                             </td>

//                                             <td>
//                                                 {appointment.patientId}
//                                             </td>

//                                             <td>
//                                                 {appointment.patientName}
//                                             </td>

//                                             <td>
//                                                 {appointment.doctorId}
//                                             </td>

//                                             <td>
//                                                 {appointment.doctorName}
//                                             </td>

//                                             <td>
//                                                 {appointment.department}
//                                             </td>

//                                             <td>
//                                                 {appointment.appointmentDate}
//                                             </td>

//                                             <td>
//                                                 {String(
//                                                     appointment.appointmentTime
//                                                 ).split(".")[0]}
//                                             </td>

//                                             <td>

//                                                 <span
//                                                     className={`appointment-status ${
//                                                         appointment.status
//                                                             ?.toLowerCase()
//                                                     }`}
//                                                 >

//                                                     {appointment.status}

//                                                 </span>

//                                             </td>

//                                             <td>
//                                                 {appointment.reason || "-"}
//                                             </td>

//                                         </tr>

//                                     )
//                                 )}

//                             </tbody>

//                         </table>

//                     </div>

//                 )}

//             </div>

//         );
//     };


//     // =========================================
//     // SIDEBAR MENU
//     // =========================================

//     const menuItems = [

//         {
//             name: "Dashboard",
//             icon: LayoutDashboard
//         },

//         {
//             name: "Find Doctors",
//             icon: Stethoscope
//         },

//         {
//             name: "Appointments",
//             icon: CalendarDays
//         },

//         {
//             name: "Medical Records",
//             icon: FileText
//         },

//         {
//             name: "My Profile",
//             icon: UserRound
//         },

//         {
//             name: "Settings",
//             icon: Settings
//         }

//     ];


//     // =========================================
//     // MAIN UI
//     // =========================================

//     return (

//         <div className="customer-layout">


//             {/* SIDEBAR */}

//             <aside
//                 className={`customer-sidebar ${
//                     sidebarOpen
//                         ? "sidebar-visible"
//                         : ""
//                 }`}
//             >

//                 <div className="customer-logo">

//                     <div className="customer-logo-icon">

//                         <Activity size={25} />

//                     </div>

//                     <div>

//                         <h2>
//                             MediCare
//                         </h2>

//                         <span>
//                             Patient Portal
//                         </span>

//                     </div>


//                     <button
//                         className="customer-close"
//                         onClick={() => setSidebarOpen(false)}
//                     >

//                         <X />

//                     </button>

//                 </div>


//                 <p className="customer-menu-title">

//                     MENU

//                 </p>


//                 <nav className="customer-navigation">

//                     {menuItems.map((item) => {

//                         const Icon = item.icon;

//                         return (

//                             <button
//                                 key={item.name}
//                                 className={`customer-menu-item ${
//                                     activePage === item.name
//                                         ? "selected"
//                                         : ""
//                                 }`}
//                                 onClick={() =>
//                                     handleNavigation(item.name)
//                                 }
//                             >

//                                 <Icon size={20} />

//                                 <span>
//                                     {item.name}
//                                 </span>

//                             </button>

//                         );

//                     })}

//                 </nav>


//                 <div className="customer-sidebar-bottom">

//                     <div className="customer-user-profile">

//                         <div className="customer-user-avatar">

//                             {(user?.username || "U")
//                                 .charAt(0)
//                                 .toUpperCase()}

//                         </div>

//                         <div>

//                             <h4>
//                                 {user?.username || "Customer"}
//                             </h4>

//                             <span>
//                                 Patient Account
//                             </span>

//                         </div>

//                     </div>


//                     <button
//                         className="customer-logout"
//                         onClick={logout}
//                     >

//                         <LogOut size={19} />

//                         Logout

//                     </button>

//                 </div>

//             </aside>


//             {/* MAIN CONTENT */}

//             <main className="customer-main">


//                 {/* HEADER */}

//                 <header className="customer-navbar">

//                     <div className="customer-nav-left">

//                         <button
//                             className="customer-mobile-menu"
//                             onClick={() =>
//                                 setSidebarOpen(true)
//                             }
//                         >

//                             <Menu />

//                         </button>


//                         <div>

//                             <h2>
//                                 {activePage}
//                             </h2>

//                             <p>
//                                 Manage your healthcare journey
//                             </p>

//                         </div>

//                     </div>


//                     <div className="customer-nav-right">

//                         <div className="customer-search">

//                             <Search size={18} />

//                             <input
//                                 placeholder="Search..."
//                             />

//                         </div>


//                         <button className="customer-notification">

//                             <Bell size={21} />

//                         </button>


//                         <div className="customer-navbar-avatar">

//                             {(user?.username || "U")
//                                 .charAt(0)
//                                 .toUpperCase()}

//                         </div>

//                     </div>

//                 </header>


//                 {/* CONTENT */}

//                 <section className="customer-content">


//                     {/* DASHBOARD */}

//                     {activePage === "Dashboard" && (

//                         <>

//                             <div className="customer-welcome">

//                                 <div>

//                                     <h1>

//                                         Hello, {
//                                             user?.username ||
//                                             "Customer"
//                                         }! 👋

//                                     </h1>

//                                     <p>

//                                         Welcome to your healthcare dashboard.

//                                     </p>

//                                 </div>


//                                 <button
//                                     className="customer-book-btn"
//                                     onClick={handleBookAppointment}
//                                 >

//                                     <Plus size={19} />

//                                     Book Appointment

//                                 </button>

//                             </div>


//                             {/* BANNER */}

//                             <div className="health-banner">

//                                 <div className="health-banner-content">

//                                     <span className="banner-tag">

//                                         <Heart size={15} />

//                                         YOUR HEALTH MATTERS

//                                     </span>


//                                     <h2>

//                                         Your Health,<br />

//                                         Our Priority.

//                                     </h2>


//                                     <p>

//                                         Find experienced doctors
//                                         and book appointments easily.

//                                     </p>


//                                     <button
//                                         onClick={() =>
//                                             handleNavigation(
//                                                 "Find Doctors"
//                                             )
//                                         }
//                                     >

//                                         Find a Doctor

//                                         <ArrowRight size={18} />

//                                     </button>

//                                 </div>


//                                 <div className="health-banner-icon">

//                                     <Stethoscope
//                                         size={125}
//                                         strokeWidth={1.2}
//                                     />

//                                 </div>

//                             </div>


//                             {/* STATS */}

//                             <div className="customer-stats">


//                                 <div className="customer-stat-card">

//                                     <div className="customer-stat-icon blue-bg">

//                                         <Stethoscope />

//                                     </div>

//                                     <p>
//                                         Available Doctors
//                                     </p>

//                                     <h2>
//                                         {doctors.length}
//                                     </h2>

//                                     <span>
//                                         Registered doctors
//                                     </span>

//                                 </div>


//                                 <div className="customer-stat-card">

//                                     <div className="customer-stat-icon green-bg">

//                                         <ShieldCheck />

//                                     </div>

//                                     <p>
//                                         Patient Account
//                                     </p>

//                                     <h2>
//                                         Active
//                                     </h2>

//                                     <span>
//                                         Secure account
//                                     </span>

//                                 </div>


//                                 <div className="customer-stat-card">

//                                     <div className="customer-stat-icon purple-bg">

//                                         <CalendarDays />

//                                     </div>

//                                     <p>
//                                         My Appointments
//                                     </p>

//                                     <h2>
//                                         {appointments.length}
//                                     </h2>

//                                     <span>
//                                         Your bookings
//                                     </span>

//                                 </div>


//                                 <div className="customer-stat-card">

//                                     <div className="customer-stat-icon orange-bg">

//                                         <FileText />

//                                     </div>

//                                     <p>
//                                         Medical Records
//                                     </p>

//                                     <h2>
//                                         --
//                                     </h2>

//                                     <span>
//                                         Medical records
//                                     </span>

//                                 </div>

//                             </div>


//                             {/* DOCTORS */}

//                             {renderDoctors()}


//                             {/* QUICK ACCESS */}

//                             <div className="customer-card">

//                                 <div className="customer-card-heading">

//                                     <div>

//                                         <h3>
//                                             Quick Access
//                                         </h3>

//                                         <p>
//                                             Access your services
//                                         </p>

//                                     </div>

//                                 </div>


//                                 <div className="customer-quick-actions">


//                                     <button
//                                         onClick={handleBookAppointment}
//                                     >

//                                         <div className="quick-blue">

//                                             <CalendarDays />

//                                         </div>

//                                         <span>
//                                             Book Appointment
//                                         </span>

//                                         <ArrowRight size={17} />

//                                     </button>


//                                     <button
//                                         onClick={() =>
//                                             handleNavigation(
//                                                 "Find Doctors"
//                                             )
//                                         }
//                                     >

//                                         <div className="quick-green">

//                                             <Stethoscope />

//                                         </div>

//                                         <span>
//                                             Find Doctors
//                                         </span>

//                                         <ArrowRight size={17} />

//                                     </button>


//                                     <button
//                                         onClick={() =>
//                                             handleNavigation(
//                                                 "Appointments"
//                                             )
//                                         }
//                                     >

//                                         <div className="quick-purple">

//                                             <FileText />

//                                         </div>

//                                         <span>
//                                             My Appointments
//                                         </span>

//                                         <ArrowRight size={17} />

//                                     </button>

//                                 </div>

//                             </div>


//                             <div className="health-tips">

//                                 <div className="health-tips-icon">

//                                     <ShieldCheck size={27} />

//                                 </div>


//                                 <div>

//                                     <h3>
//                                         Stay Healthy, Stay Happy!
//                                     </h3>

//                                     <p>

//                                         Schedule regular health checkups
//                                         and take care of your health.

//                                     </p>

//                                 </div>

//                             </div>

//                         </>

//                     )}


//                     {/* FIND DOCTORS */}

//                     {activePage === "Find Doctors" && (

//                         <>

//                             <div className="customer-welcome">

//                                 <div>

//                                     <h1>
//                                         Find Your Doctor
//                                     </h1>

//                                     <p>
//                                         Browse our doctors.
//                                     </p>

//                                 </div>

//                             </div>


//                             {renderDoctors()}

//                         </>

//                     )}


//                     {/* APPOINTMENTS */}

//                     {activePage === "Appointments" && (

//                         <>

//                             <div className="customer-welcome">

//                                 <div>

//                                     <h1>
//                                         My Appointments
//                                     </h1>

//                                     <p>
//                                         Your personal appointment history
//                                     </p>

//                                 </div>


//                                 <button
//                                     className="customer-book-btn"
//                                     onClick={handleBookAppointment}
//                                 >

//                                     <Plus size={18} />

//                                     Book New

//                                 </button>

//                             </div>


//                             {renderAppointments()}

//                         </>

//                     )}


//                     {/* OTHER PAGES */}

//                     {(
//                         activePage === "Medical Records" ||
//                         activePage === "My Profile" ||
//                         activePage === "Settings"
//                     ) && (

//                         <div className="customer-card">

//                             <h3>
//                                 {activePage}
//                             </h3>

//                             <p>
//                                 This section will be available soon.
//                             </p>

//                         </div>

//                     )}


//                     {/* FOOTER */}

//                     <footer className="customer-footer">

//                         © 2026 MediCare Clinic. All rights reserved.

//                     </footer>


//                 </section>

//             </main>


//             {/* MOBILE OVERLAY */}

//             {sidebarOpen && (

//                 <div
//                     className="customer-overlay"
//                     onClick={() =>
//                         setSidebarOpen(false)
//                     }
//                 />

//             )}

//         </div>

//     );

// }

// export default CustomerHome;

import { useEffect, useState } from "react";
import axios from "axios";
import { useNavigate } from "react-router-dom";
import {
    FaHeartbeat,
    FaThLarge,
    FaUserMd,
    FaCalendarAlt,
    FaFileMedical,
    FaUser,
    FaCog,
    FaSignOutAlt,
    FaBell,
    FaSearch,
    FaPlus,
    FaSyncAlt,
    FaStethoscope,
    FaClock,
    FaCheckCircle,
    FaTimesCircle
} from "react-icons/fa";
import "./CustomerHome.css";

const API = "https://localhost:7117/api";

function CustomerHome() {

    const navigate = useNavigate();

    const token = sessionStorage.getItem("token");

    const storedUser = JSON.parse(
        sessionStorage.getItem("user") || "{}"
    );

    const username = storedUser.username || "Customer";

    const [activePage, setActivePage] = useState("Dashboard");

    const [doctors, setDoctors] = useState([]);
    const [appointments, setAppointments] = useState([]);
    const [medicalRecords, setMedicalRecords] = useState([]);

    const [doctorLoading, setDoctorLoading] = useState(false);
    const [appointmentLoading, setAppointmentLoading] = useState(false);
    const [medicalLoading, setMedicalLoading] = useState(false);

    const [doctorError, setDoctorError] = useState("");
    const [appointmentError, setAppointmentError] = useState("");
    const [medicalError, setMedicalError] = useState("");

    const [searchText, setSearchText] = useState("");

    const [sidebarOpen, setSidebarOpen] = useState(false);

    // ------------------------------------------------
    // AXIOS REQUEST CONFIG
    // ------------------------------------------------

    const getConfig = () => ({
        headers: {
            Authorization: `Bearer ${token}`
        }
    });

    // ------------------------------------------------
    // LOAD DOCTORS
    // ------------------------------------------------

    const getDoctors = async () => {

        try {

            setDoctorLoading(true);
            setDoctorError("");

            const response = await axios.get(
                `${API}/Doctor/getdata`,
                getConfig()
            );

            setDoctors(
                Array.isArray(response.data)
                    ? response.data
                    : []
            );

        } catch (error) {

            console.error("Doctor API Error:", error);

            setDoctorError(
                error.response?.data?.message ||
                "Unable to load doctors."
            );

        } finally {

            setDoctorLoading(false);

        }
    };

    // ------------------------------------------------
    // LOAD MY APPOINTMENTS
    // ------------------------------------------------

    const getAppointments = async () => {

        try {

            setAppointmentLoading(true);
            setAppointmentError("");

            const response = await axios.get(
                `${API}/Appointment/my`,
                getConfig()
            );

            setAppointments(
                Array.isArray(response.data)
                    ? response.data
                    : []
            );

        } catch (error) {

            console.error("Appointment API Error:", error);

            setAppointmentError(
                error.response?.data?.message ||
                "Unable to load appointments."
            );

        } finally {

            setAppointmentLoading(false);

        }
    };

    // ------------------------------------------------
    // LOAD MY MEDICAL RECORDS
    // ------------------------------------------------

    const getMedicalRecords = async () => {

        try {

            setMedicalLoading(true);
            setMedicalError("");

            const response = await axios.get(
                `${API}/CustomerMedicalRecords/my`,
                getConfig()
            );

            setMedicalRecords(
                Array.isArray(response.data)
                    ? response.data
                    : []
            );

        } catch (error) {

            console.error("Medical Records API Error:", error);

            setMedicalError(
                error.response?.data?.message ||
                "Unable to load medical records."
            );

        } finally {

            setMedicalLoading(false);

        }
    };

    // ------------------------------------------------
    // INITIAL LOAD
    // ------------------------------------------------

    useEffect(() => {

        if (!token) {

            navigate("/");
            return;

        }

        getDoctors();
        getAppointments();
        getMedicalRecords();

    }, []);

    // ------------------------------------------------
    // NAVIGATION
    // ------------------------------------------------

    const handleNavigation = (page) => {

        setActivePage(page);
        setSidebarOpen(false);
        setSearchText("");

        if (page === "Dashboard") {
            getAppointments();
            getDoctors();
            getMedicalRecords();
        }

        if (page === "Find Doctors") {
            getDoctors();
        }

        if (page === "Appointments") {
            getAppointments();
        }

        if (page === "Medical Records") {
            getMedicalRecords();
        }
    };

    // ------------------------------------------------
    // LOGOUT
    // ------------------------------------------------

    const handleLogout = () => {

        sessionStorage.removeItem("token");
        sessionStorage.removeItem("user");

        navigate("/");
    };

    // ------------------------------------------------
    // BOOK APPOINTMENT
    // ------------------------------------------------

    const handleBookDoctor = (doctor) => {

        navigate("/book-appointment", {
            state: {
                doctor: doctor
            }
        });

    };

    const handleBookNew = () => {

        navigate("/book-appointment");

    };

    // ------------------------------------------------
    // HELPER FUNCTIONS
    // ------------------------------------------------

    const getValue = (obj, ...keys) => {

        if (!obj) return "";

        for (const key of keys) {

            if (obj[key] !== undefined && obj[key] !== null) {
                return obj[key];
            }

        }

        return "";
    };

    const formatDate = (date) => {

        if (!date) return "-";

        const value = String(date).substring(0, 10);

        const parts = value.split("-");

        if (parts.length === 3) {
            return `${parts[2]}-${parts[1]}-${parts[0]}`;
        }

        return value;
    };

    const formatTime = (time) => {

        if (!time) return "-";

        return String(time).substring(0, 8);

    };

    const getAppointmentStatus = (appointment) => {

        return getValue(
            appointment,
            "status",
            "Status"
        ) || "Pending";

    };

    const getStatusClass = (status) => {

        const value = String(status).toLowerCase();

        if (value.includes("confirm")) {
            return "status-confirmed";
        }

        if (value.includes("cancel")) {
            return "status-cancelled";
        }

        return "status-pending";

    };

    const getDoctorId = (doctor) => {

        return getValue(
            doctor,
            "id",
            "doctorid",
            "doctorId"
        );

    };

    const getDoctorName = (doctor) => {

        return getValue(
            doctor,
            "name",
            "doctorname",
            "doctorName"
        ) || "Doctor";

    };

    const getDoctorDepartment = (doctor) => {

        return getValue(
            doctor,
            "department",
            "doctordepartment",
            "doctorDepartment"
        ) || "General";

    };

    // ------------------------------------------------
    // SEARCH
    // ------------------------------------------------

    const filteredDoctors = doctors.filter((doctor) => {

        const name = String(getDoctorName(doctor)).toLowerCase();

        const department = String(
            getDoctorDepartment(doctor)
        ).toLowerCase();

        const search = searchText.toLowerCase();

        return (
            name.includes(search) ||
            department.includes(search) ||
            String(getDoctorId(doctor)).toLowerCase().includes(search)
        );

    });

    const filteredAppointments = appointments.filter((appointment) => {

        const doctorName = String(
            getValue(
                appointment,
                "doctorName",
                "doctorname"
            )
        ).toLowerCase();

        const reason = String(
            getValue(
                appointment,
                "reason",
                "Reason"
            )
        ).toLowerCase();

        const status = String(
            getValue(
                appointment,
                "status",
                "Status"
            )
        ).toLowerCase();

        return (
            doctorName.includes(searchText.toLowerCase()) ||
            reason.includes(searchText.toLowerCase()) ||
            status.includes(searchText.toLowerCase())
        );

    });

    const filteredMedicalRecords = medicalRecords.filter((record) => {

        const diagnosis = String(
            getValue(
                record,
                "Diagnosis",
                "diagnosis"
            )
        ).toLowerCase();

        const prescription = String(
            getValue(
                record,
                "Prescription",
                "prescription"
            )
        ).toLowerCase();

        const doctorName = String(
            getValue(
                record,
                "doctorName",
                "DoctorName"
            )
        ).toLowerCase();

        const search = searchText.toLowerCase();

        return (
            diagnosis.includes(search) ||
            prescription.includes(search) ||
            doctorName.includes(search)
        );

    });

    // ------------------------------------------------
    // SIDEBAR
    // ------------------------------------------------

    const menuItems = [
        {
            name: "Dashboard",
            icon: <FaThLarge />
        },
        {
            name: "Find Doctors",
            icon: <FaUserMd />
        },
        {
            name: "Appointments",
            icon: <FaCalendarAlt />
        },
        {
            name: "Medical Records",
            icon: <FaFileMedical />
        },
        {
            name: "My Profile",
            icon: <FaUser />
        },
        {
            name: "Settings",
            icon: <FaCog />
        }
    ];

    // ------------------------------------------------
    // DASHBOARD
    // ------------------------------------------------

    const renderDashboard = () => {

        const upcomingAppointments = appointments.filter(
            appointment => {

                const status = String(
                    getAppointmentStatus(appointment)
                ).toLowerCase();

                return !status.includes("cancel");

            }
        );

        return (

            <>

                <div className="customer-welcome">

                    <div>

                        <h1>
                            Welcome, {username}
                        </h1>

                        <p>
                            Manage your healthcare journey with MedCare.
                        </p>

                    </div>

                    <button
                        className="customer-primary-button"
                        onClick={handleBookNew}
                    >
                        <FaPlus />
                        Book New
                    </button>

                </div>

                <div className="customer-stats-grid">

                    <div className="customer-stat-card">

                        <div className="customer-stat-icon blue">
                            <FaCalendarAlt />
                        </div>

                        <div>
                            <p>Total Appointments</p>
                            <h2>{appointments.length}</h2>
                        </div>

                    </div>

                    <div className="customer-stat-card">

                        <div className="customer-stat-icon green">
                            <FaCheckCircle />
                        </div>

                        <div>
                            <p>My Medical Records</p>
                            <h2>{medicalRecords.length}</h2>
                        </div>

                    </div>

                    <div className="customer-stat-card">

                        <div className="customer-stat-icon purple">
                            <FaUserMd />
                        </div>

                        <div>
                            <p>Available Doctors</p>
                            <h2>{doctors.length}</h2>
                        </div>

                    </div>

                    <div className="customer-stat-card">

                        <div className="customer-stat-icon orange">
                            <FaClock />
                        </div>

                        <div>
                            <p>Appointments</p>
                            <h2>{upcomingAppointments.length}</h2>
                        </div>

                    </div>

                </div>

                <div className="customer-card">

                    <div className="customer-card-heading">

                        <div>

                            <h3>Recent Appointments</h3>

                            <p>
                                Your latest appointment history
                            </p>

                        </div>

                        <button
                            className="customer-outline-button"
                            onClick={() => handleNavigation("Appointments")}
                        >
                            View All
                        </button>

                    </div>

                    {appointmentLoading ? (

                        <div className="customer-empty">
                            Loading appointments...
                        </div>

                    ) : appointments.length === 0 ? (

                        <div className="customer-empty">
                            No appointments found.
                        </div>

                    ) : (

                        <div className="customer-table-wrapper">

                            <table className="customer-table">

                                <thead>

                                    <tr>
                                        <th>Appointment ID</th>
                                        <th>Doctor</th>
                                        <th>Department</th>
                                        <th>Date</th>
                                        <th>Time</th>
                                        <th>Status</th>
                                    </tr>

                                </thead>

                                <tbody>

                                    {appointments.slice(0, 5).map(
                                        (appointment, index) => (

                                            <tr key={index}>

                                                <td>
                                                    {getValue(
                                                        appointment,
                                                        "appointmentId",
                                                        "AppointmentId"
                                                    )}
                                                </td>

                                                <td>
                                                    {getValue(
                                                        appointment,
                                                        "doctorName",
                                                        "doctorname"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {getValue(
                                                        appointment,
                                                        "department",
                                                        "doctorDepartment",
                                                        "doctordepartment"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {formatDate(
                                                        getValue(
                                                            appointment,
                                                            "appointmentDate",
                                                            "AppointmentDate"
                                                        )
                                                    )}
                                                </td>

                                                <td>
                                                    {formatTime(
                                                        getValue(
                                                            appointment,
                                                            "appointmentTime",
                                                            "AppointmentTime"
                                                        )
                                                    )}
                                                </td>

                                                <td>

                                                    <span className={`customer-status ${getStatusClass(
                                                        getAppointmentStatus(appointment)
                                                    )}`}>

                                                        {getAppointmentStatus(appointment)}

                                                    </span>

                                                </td>

                                            </tr>

                                        )
                                    )}

                                </tbody>

                            </table>

                        </div>

                    )}

                </div>

                <div className="customer-card">

                    <div className="customer-card-heading">

                        <div>

                            <h3>Available Doctors</h3>

                            <p>
                                Find doctors for your healthcare needs
                            </p>

                        </div>

                        <button
                            className="customer-outline-button"
                            onClick={() => handleNavigation("Find Doctors")}
                        >
                            View All
                        </button>

                    </div>

                    {doctorLoading ? (

                        <div className="customer-empty">
                            Loading doctors...
                        </div>

                    ) : doctors.length === 0 ? (

                        <div className="customer-empty">
                            No doctors found.
                        </div>

                    ) : (

                        <div className="customer-doctors-grid">

                            {doctors.slice(0, 3).map(
                                (doctor, index) => (

                                    <div
                                        className="customer-doctor-card"
                                        key={index}
                                    >

                                        <div className="customer-doctor-avatar">
                                            <FaUserMd />
                                        </div>

                                        <h3>
                                            {getDoctorName(doctor)}
                                        </h3>

                                        <p className="customer-doctor-department">
                                            {getDoctorDepartment(doctor)}
                                        </p>

                                        <p className="customer-doctor-id">
                                            Doctor ID: {getDoctorId(doctor)}
                                        </p>

                                        <button
                                            className="customer-primary-button full"
                                            onClick={() => handleBookDoctor(doctor)}
                                        >
                                            Book Appointment
                                        </button>

                                    </div>

                                )
                            )}

                        </div>

                    )}

                </div>

            </>

        );

    };

    // ------------------------------------------------
    // FIND DOCTORS
    // ------------------------------------------------

    const renderDoctors = () => {

        return (

            <>

                <div className="customer-welcome">

                    <div>

                        <h1>Find Doctors</h1>

                        <p>
                            Explore our doctors and book your appointment.
                        </p>

                    </div>

                    <button
                        className="customer-outline-button"
                        onClick={getDoctors}
                    >
                        <FaSyncAlt />
                        Refresh
                    </button>

                </div>

                {doctorLoading ? (

                    <div className="customer-card customer-empty">
                        Loading doctors...
                    </div>

                ) : doctorError ? (

                    <div className="customer-card customer-error">

                        {doctorError}

                        <button
                            className="customer-primary-button"
                            onClick={getDoctors}
                        >
                            Retry
                        </button>

                    </div>

                ) : filteredDoctors.length === 0 ? (

                    <div className="customer-card customer-empty">
                        No doctors found.
                    </div>

                ) : (

                    <div className="customer-doctors-grid">

                        {filteredDoctors.map((doctor, index) => (

                            <div
                                className="customer-doctor-card"
                                key={index}
                            >

                                <div className="customer-doctor-top">

                                    <div className="customer-doctor-avatar">
                                        <FaUserMd />
                                    </div>

                                    <span className="customer-available">
                                        Available
                                    </span>

                                </div>

                                <h3>
                                    {getDoctorName(doctor)}
                                </h3>

                                <p className="customer-doctor-department">
                                    <FaStethoscope />
                                    {" "}
                                    {getDoctorDepartment(doctor)}
                                </p>

                                <div className="customer-doctor-id">

                                    Doctor ID:
                                    {" "}
                                    {getDoctorId(doctor)}

                                </div>

                                <button
                                    className="customer-primary-button full"
                                    onClick={() => handleBookDoctor(doctor)}
                                >
                                    <FaCalendarAlt />
                                    Book Appointment
                                </button>

                            </div>

                        ))}

                    </div>

                )}

            </>

        );

    };

    // ------------------------------------------------
    // APPOINTMENTS
    // ------------------------------------------------

    const renderAppointments = () => {

        return (

            <>

                <div className="customer-welcome">

                    <div>

                        <h1>My Appointments</h1>

                        <p>
                            View your booked appointments.
                        </p>

                    </div>

                    <button
                        className="customer-primary-button"
                        onClick={handleBookNew}
                    >
                        <FaPlus />
                        Book New
                    </button>

                </div>

                <div className="customer-card">

                    <div className="customer-card-heading">

                        <div>

                            <h3>Appointment History</h3>

                            <p>
                                Your personal appointment history
                            </p>

                        </div>

                        <button
                            className="customer-outline-button"
                            onClick={getAppointments}
                            disabled={appointmentLoading}
                        >
                            <FaSyncAlt />
                            Refresh
                        </button>

                    </div>

                    {appointmentLoading ? (

                        <div className="customer-empty">
                            Loading appointments...
                        </div>

                    ) : appointmentError ? (

                        <div className="customer-error">
                            {appointmentError}
                        </div>

                    ) : filteredAppointments.length === 0 ? (

                        <div className="customer-empty">
                            No appointments found.
                        </div>

                    ) : (

                        <div className="customer-table-wrapper">

                            <table className="customer-table">

                                <thead>

                                    <tr>
                                        <th>Appointment ID</th>
                                        <th>Patient ID</th>
                                        <th>Doctor ID</th>
                                        <th>Doctor Name</th>
                                        <th>Department</th>
                                        <th>Date</th>
                                        <th>Time</th>
                                        <th>Status</th>
                                        <th>Reason</th>
                                    </tr>

                                </thead>

                                <tbody>

                                    {filteredAppointments.map(
                                        (appointment, index) => (

                                            <tr key={index}>

                                                <td>
                                                    {getValue(
                                                        appointment,
                                                        "appointmentId",
                                                        "AppointmentId"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {getValue(
                                                        appointment,
                                                        "patientId",
                                                        "PatientId"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {getValue(
                                                        appointment,
                                                        "doctorId",
                                                        "DoctorId"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {getValue(
                                                        appointment,
                                                        "doctorName",
                                                        "DoctorName",
                                                        "doctorname"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {getValue(
                                                        appointment,
                                                        "department",
                                                        "Department",
                                                        "doctorDepartment"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {formatDate(
                                                        getValue(
                                                            appointment,
                                                            "appointmentDate",
                                                            "AppointmentDate"
                                                        )
                                                    )}
                                                </td>

                                                <td>
                                                    {formatTime(
                                                        getValue(
                                                            appointment,
                                                            "appointmentTime",
                                                            "AppointmentTime"
                                                        )
                                                    )}
                                                </td>

                                                <td>

                                                    <span className={`customer-status ${getStatusClass(
                                                        getAppointmentStatus(appointment)
                                                    )}`}>

                                                        {getAppointmentStatus(appointment)}

                                                    </span>

                                                </td>

                                                <td>
                                                    {getValue(
                                                        appointment,
                                                        "reason",
                                                        "Reason"
                                                    ) || "General Consultation"}
                                                </td>

                                            </tr>

                                        )
                                    )}

                                </tbody>

                            </table>

                        </div>

                    )}

                </div>

            </>

        );

    };

    // ------------------------------------------------
    // MEDICAL RECORDS
    // ------------------------------------------------

    const renderMedicalRecords = () => {

        return (

            <>

                <div className="customer-welcome">

                    <div>

                        <h1>My Medical Records</h1>

                        <p>
                            Your personal medical history.
                        </p>

                    </div>

                    <button
                        className="customer-outline-button"
                        onClick={getMedicalRecords}
                        disabled={medicalLoading}
                    >
                        <FaSyncAlt />
                        Refresh
                    </button>

                </div>

                <div className="customer-card">

                    <div className="customer-card-heading">

                        <div>

                            <h3>Medical History</h3>

                            <p>
                                Diagnoses, prescriptions and medical visits
                            </p>

                        </div>

                        <div className="customer-record-count">

                            {medicalRecords.length}
                            {" "}
                            Records

                        </div>

                    </div>

                    {medicalLoading ? (

                        <div className="customer-empty">
                            Loading medical records...
                        </div>

                    ) : medicalError ? (

                        <div className="customer-error">
                            {medicalError}
                        </div>

                    ) : filteredMedicalRecords.length === 0 ? (

                        <div className="customer-empty">
                            No medical records found.
                        </div>

                    ) : (

                        <div className="customer-table-wrapper">

                            <table className="customer-table">

                                <thead>

                                    <tr>
                                        <th>Record ID</th>
                                        <th>Appointment ID</th>
                                        <th>Doctor ID</th>
                                        <th>Diagnosis</th>
                                        <th>Prescription</th>
                                        <th>Notes</th>
                                        <th>Record Date</th>
                                    </tr>

                                </thead>

                                <tbody>

                                    {filteredMedicalRecords.map(
                                        (record, index) => (

                                            <tr key={index}>

                                                <td>
                                                    {getValue(
                                                        record,
                                                        "RecordId",
                                                        "recordId"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {getValue(
                                                        record,
                                                        "AppointmentId",
                                                        "appointmentId"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {getValue(
                                                        record,
                                                        "DoctorId",
                                                        "doctorId"
                                                    ) || "-"}
                                                </td>

                                                <td className="customer-diagnosis">
                                                    {getValue(
                                                        record,
                                                        "Diagnosis",
                                                        "diagnosis"
                                                    ) || "-"}
                                                </td>

                                                <td className="customer-prescription">
                                                    {getValue(
                                                        record,
                                                        "Prescription",
                                                        "prescription"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {getValue(
                                                        record,
                                                        "Notes",
                                                        "notes"
                                                    ) || "-"}
                                                </td>

                                                <td>
                                                    {formatDate(
                                                        getValue(
                                                            record,
                                                            "RecordDate",
                                                            "recordDate"
                                                        )
                                                    )}
                                                </td>

                                            </tr>

                                        )
                                    )}

                                </tbody>

                            </table>

                        </div>

                    )}

                </div>

            </>

        );

    };

    // ------------------------------------------------
    // PROFILE
    // ------------------------------------------------

    const renderProfile = () => {

        return (

            <>

                <div className="customer-welcome">

                    <div>

                        <h1>My Profile</h1>

                        <p>
                            Your account information.
                        </p>

                    </div>

                </div>

                <div className="customer-card customer-profile-card">

                    <div className="customer-profile-avatar">
                        {username.charAt(0).toUpperCase()}
                    </div>

                    <div className="customer-profile-info">

                        <h2>{username}</h2>

                        <p>
                            Customer Account
                        </p>

                        <div className="customer-profile-detail">

                            <strong>Username:</strong>

                            <span>
                                {username}
                            </span>

                        </div>

                        <div className="customer-profile-detail">

                            <strong>Role:</strong>

                            <span>
                                {storedUser.role || "Customer"}
                            </span>

                        </div>

                        <div className="customer-profile-detail">

                            <strong>Authentication:</strong>

                            <span>
                                JWT Protected
                            </span>

                        </div>

                    </div>

                </div>

            </>

        );

    };

    // ------------------------------------------------
    // SETTINGS
    // ------------------------------------------------

    const renderSettings = () => {

        return (

            <>

                <div className="customer-welcome">

                    <div>

                        <h1>Settings</h1>

                        <p>
                            Manage your account session.
                        </p>

                    </div>

                </div>

                <div className="customer-card">

                    <h3>Account Security</h3>

                    <p>
                        Your account is protected by JWT authentication.
                    </p>

                    <button
                        className="customer-logout-button settings-logout"
                        onClick={handleLogout}
                    >
                        <FaSignOutAlt />
                        Logout
                    </button>

                </div>

            </>

        );

    };

    // ------------------------------------------------
    // CONTENT ROUTING
    // ------------------------------------------------

    const renderContent = () => {

        switch (activePage) {

            case "Dashboard":
                return renderDashboard();

            case "Find Doctors":
                return renderDoctors();

            case "Appointments":
                return renderAppointments();

            case "Medical Records":
                return renderMedicalRecords();

            case "My Profile":
                return renderProfile();

            case "Settings":
                return renderSettings();

            default:
                return renderDashboard();

        }

    };

    // ------------------------------------------------
    // MAIN UI
    // ------------------------------------------------

    return (

        <div className="customer-layout">

            {/* MOBILE SIDEBAR OVERLAY */}

            {sidebarOpen && (
                <div
                    className="customer-overlay"
                    onClick={() => setSidebarOpen(false)}
                />
            )}

            {/* SIDEBAR */}

            <aside className={`customer-sidebar ${sidebarOpen ? "open" : ""}`}>

                <div className="customer-brand">

                    <div className="customer-brand-icon">
                        <FaHeartbeat />
                    </div>

                    <div>

                        <h2>MedCare</h2>

                        <span>
                            Patient Portal
                        </span>

                    </div>

                </div>

                <div className="customer-menu-label">
                    MENU
                </div>

                <nav className="customer-nav">

                    {menuItems.map((item, index) => (

                        <button
                            key={index}
                            className={`customer-nav-item ${
                                activePage === item.name
                                    ? "active"
                                    : ""
                            }`}
                            onClick={() => handleNavigation(item.name)}
                        >

                            <span className="customer-nav-icon">
                                {item.icon}
                            </span>

                            <span>
                                {item.name}
                            </span>

                        </button>

                    ))}

                </nav>

                <div className="customer-sidebar-bottom">

                    <div className="customer-user-info">

                        <div className="customer-user-avatar">
                            {username.charAt(0).toUpperCase()}
                        </div>

                        <div>

                            <h4>
                                {username}
                            </h4>

                            <p>
                                Patient Account
                            </p>

                        </div>

                    </div>

                    <button
                        className="customer-logout-button"
                        onClick={handleLogout}
                    >

                        <FaSignOutAlt />

                        Logout

                    </button>

                </div>

            </aside>

            {/* MAIN AREA */}

            <main className="customer-main">

                {/* HEADER */}

                <header className="customer-header">

                    <button
                        className="customer-mobile-menu"
                        onClick={() => setSidebarOpen(!sidebarOpen)}
                    >
                        ☰
                    </button>

                    <div className="customer-header-title">

                        <h2>
                            {activePage}
                        </h2>

                        <p>
                            Manage your healthcare journey
                        </p>

                    </div>

                    <div className="customer-header-right">

                        <div className="customer-search">

                            <FaSearch />

                            <input
                                type="text"
                                placeholder="Search..."
                                value={searchText}
                                onChange={(e) => setSearchText(e.target.value)}
                            />

                        </div>

                        <button className="customer-bell-button">
                            <FaBell />
                        </button>

                        <div className="customer-header-avatar">
                            {username.charAt(0).toUpperCase()}
                        </div>

                    </div>

                </header>

                {/* CONTENT */}

                <div className="customer-content">

                    {renderContent()}

                </div>

                {/* FOOTER */}

                <footer className="customer-footer">

                    © 2026 MedCare Clinic. All rights reserved.

                </footer>

            </main>

        </div>

    );

}

export default CustomerHome;