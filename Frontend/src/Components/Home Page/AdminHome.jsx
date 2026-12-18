
import { useState, useEffect, useCallback } from "react";
import { useNavigate } from "react-router-dom";
import axios from "axios";

import {
    LayoutDashboard,
    Users,
    CalendarDays,
    Stethoscope,
    FileText,
    Settings,
    LogOut,
    Bell,
    Search,
    Menu,
    X,
    Activity,
    UserRound,
    Clock,
    CheckCircle,
    ArrowUpRight,
    RefreshCw,
    TrendingUp,
    AlertCircle
} from "lucide-react";

import "./AdminHome.css";

// Backend URL
const API = "https://localhost:7117/api";

// API endpoints
const ENDPOINTS = {
    patients: `${API}/Patient/getdata`,
    doctors: `${API}/Doctor/getdata`,
    appointments: `${API}/Appointment/getdata`
};

// Case-insensitive property helper
const field = (obj, ...names) => {
    if (!obj) return null;

    for (const name of names) {
        if (obj[name] !== undefined && obj[name] !== null) {
            return obj[name];
        }

        const key = Object.keys(obj).find(
            k => k.toLowerCase() === name.toLowerCase()
        );

        if (key && obj[key] !== null) {
            return obj[key];
        }
    }

    return null;
};

// Handle API response arrays
const getArray = (response) => {
    const data = response.data;

    if (Array.isArray(data)) return data;
    if (Array.isArray(data?.data)) return data.data;
    if (Array.isArray(data?.result)) return data.result;

    return [];
};

// Format date
const formatDate = (date) => {
    if (!date) return "-";

    const parsed = new Date(date);

    if (Number.isNaN(parsed.getTime())) return String(date);

    return parsed.toLocaleDateString("en-IN", {
        day: "2-digit",
        month: "short",
        year: "numeric"
    });
};

// Get initials
const getInitials = (name) => {
    if (!name) return "NA";

    return String(name)
        .trim()
        .split(/\s+/)
        .slice(0, 2)
        .map(x => x[0])
        .join("")
        .toUpperCase();
};

// Appointment status class
const statusClass = (status) => {
    const value = String(status || "").toLowerCase();

    if (value.includes("confirm")) return "confirmed";
    if (value.includes("pending")) return "pending";
    if (value.includes("cancel")) return "cancelled";
    if (value.includes("complete")) return "completed";

    return "pending";
};

function AdminHome() {

    const navigate = useNavigate();

    // User
    const user = JSON.parse(
        sessionStorage.getItem("user") || "null"
    );

    // Navigation
    const [activePage, setActivePage] = useState("Dashboard");
    const [sidebarOpen, setSidebarOpen] = useState(false);
    const [searchText, setSearchText] = useState("");

    // Database data
    const [patients, setPatients] = useState([]);
    const [doctors, setDoctors] = useState([]);
    const [appointments, setAppointments] = useState([]);

    // Loading
    const [loading, setLoading] = useState(false);
    const [patientLoading, setPatientLoading] = useState(false);
    const [doctorLoading, setDoctorLoading] = useState(false);
    const [appointmentLoading, setAppointmentLoading] = useState(false);

    // Errors
    const [dashboardError, setDashboardError] = useState("");
    const [patientError, setPatientError] = useState("");
    const [doctorError, setDoctorError] = useState("");
    const [appointmentError, setAppointmentError] = useState("");

    // API configuration
    const apiConfig = () => {
        const token = sessionStorage.getItem("token");

        return token
            ? {
                headers: {
                    Authorization: `Bearer ${token}`
                }
            }
            : {};
    };

    // Get error message
    const errorMessage = (error) => {
        if (error.response?.status === 401) {
            return "Unauthorized. Please login again.";
        }

        if (error.response?.status === 404) {
            return "API endpoint not found. Check backend route.";
        }

        return (
            error.response?.data?.message ||
            error.message ||
            "Unable to fetch data from server."
        );
    };

    // Fetch Patients
    const getPatients = useCallback(async () => {
        try {
            setPatientLoading(true);
            setPatientError("");

            const response = await axios.get(
                ENDPOINTS.patients,
                apiConfig()
            );

            setPatients(getArray(response));

        } catch (error) {
            console.error("Patient API:", error);
            setPatientError(errorMessage(error));
        } finally {
            setPatientLoading(false);
        }
    }, []);

    // Fetch Doctors
    const getDoctors = useCallback(async () => {
        try {
            setDoctorLoading(true);
            setDoctorError("");

            const response = await axios.get(
                ENDPOINTS.doctors,
                apiConfig()
            );

            setDoctors(getArray(response));

        } catch (error) {
            console.error("Doctor API:", error);
            setDoctorError(errorMessage(error));
        } finally {
            setDoctorLoading(false);
        }
    }, []);

    // Fetch Appointments
    const getAppointments = useCallback(async () => {
        try {
            setAppointmentLoading(true);
            setAppointmentError("");

            const response = await axios.get(
                ENDPOINTS.appointments,
                apiConfig()
            );

            setAppointments(getArray(response));

        } catch (error) {
            console.error("Appointment API:", error);
            setAppointmentError(errorMessage(error));
        } finally {
            setAppointmentLoading(false);
        }
    }, []);

    // Load all dashboard data
    const refreshDashboard = useCallback(async () => {
        setLoading(true);
        setDashboardError("");

        const results = await Promise.allSettled([
            getPatients(),
            getDoctors(),
            getAppointments()
        ]);

        const failed = results.filter(
            result => result.status === "rejected"
        );

        // Individual fetch functions handle their own errors.
        // This is a fallback for unexpected failures.
        if (failed.length > 0) {
            setDashboardError("Some dashboard data could not be loaded.");
        }

        setLoading(false);
    }, [getPatients, getDoctors, getAppointments]);

    // Initial dashboard load
    useEffect(() => {
        refreshDashboard();
    }, [refreshDashboard]);

    // Sidebar navigation
    const handleMenuClick = (page) => {
        setActivePage(page);
        setSidebarOpen(false);

        if (page === "Dashboard") {
            refreshDashboard();
        }

        if (page === "Patients") {
            getPatients();
        }

        if (page === "Doctors") {
            getDoctors();
        }

        if (page === "Appointments") {
            getAppointments();
        }

        if (page === "Reports") {
            getAppointments();
        }
    };

    // Logout
    const logout = () => {
        sessionStorage.clear();
        navigate("/", { replace: true });
    };

    // Menu items
    const menuItems = [
        { name: "Dashboard", icon: LayoutDashboard },
        { name: "Patients", icon: Users },
        { name: "Appointments", icon: CalendarDays },
        { name: "Doctors", icon: Stethoscope },
        { name: "Reports", icon: FileText },
        { name: "Settings", icon: Settings }
    ];

    // Dashboard statistics
    const totalPatients = patients.length;
    const totalDoctors = doctors.length;
    const totalAppointments = appointments.length;

    const pendingAppointments = appointments.filter(a =>
        String(field(a, "status", "Status") || "")
            .toLowerCase()
            .includes("pending")
    ).length;

    const confirmedAppointments = appointments.filter(a =>
        String(field(a, "status", "Status") || "")
            .toLowerCase()
            .includes("confirm")
    ).length;

    const cancelledAppointments = appointments.filter(a =>
        String(field(a, "status", "Status") || "")
            .toLowerCase()
            .includes("cancel")
    ).length;

    // Sort recent appointments
    const recentAppointments = [...appointments]
        .sort((a, b) => {
            const dateA = new Date(
                field(a, "appointmentDate", "AppointmentDate") || 0
            ).getTime();

            const dateB = new Date(
                field(b, "appointmentDate", "AppointmentDate") || 0
            ).getTime();

            return dateB - dateA;
        })
        .slice(0, 5);

    // Search filter
    const filteredPatients = patients.filter(p =>
        JSON.stringify(p).toLowerCase().includes(searchText.toLowerCase())
    );

    const filteredDoctors = doctors.filter(d =>
        JSON.stringify(d).toLowerCase().includes(searchText.toLowerCase())
    );

    const filteredAppointments = appointments.filter(a =>
        JSON.stringify(a).toLowerCase().includes(searchText.toLowerCase())
    );

    // Error component
    const ErrorBox = ({ message, retry }) => {
        if (!message) return null;

        return (
            <div className="api-error">
                <AlertCircle size={18} />
                <span>{message}</span>
                <button onClick={retry}>Retry</button>
            </div>
        );
    };

    // Generic table
    const DataTable = ({
        columns,
        data,
        loading: isLoading,
        error,
        retry,
        emptyMessage
    }) => (
        <div className="content-card">
            <div className="table-wrapper">

                {isLoading ? (
                    <div className="empty-state">
                        <RefreshCw className="spin" />
                        Loading data...
                    </div>
                ) : error ? (
                    <ErrorBox message={error} retry={retry} />
                ) : data.length === 0 ? (
                    <div className="empty-state">
                        {emptyMessage || "No records found."}
                    </div>
                ) : (
                    <table>
                        <thead>
                            <tr>
                                {columns.map(column => (
                                    <th key={column.label}>
                                        {column.label}
                                    </th>
                                ))}
                            </tr>
                        </thead>

                        <tbody>
                            {data.map((item, index) => (
                                <tr key={index}>
                                    {columns.map(column => (
                                        <td key={column.label}>
                                            {column.render
                                                ? column.render(item)
                                                : field(item, ...column.keys) ?? "-"}
                                        </td>
                                    ))}
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}

            </div>
        </div>
    );

    // Appointment table columns
    const appointmentColumns = [
        {
            label: "Patient",
            render: a => {
                const name = field(a, "patientName", "PatientName");

                return (
                    <div className="patient-name">
                        <div className="patient-avatar">
                            {getInitials(name)}
                        </div>
                        <span>{name || "-"}</span>
                    </div>
                );
            }
        },
        {
            label: "Doctor",
            keys: ["doctorName", "DoctorName"]
        },
        {
            label: "Date",
            render: a => formatDate(
                field(a, "appointmentDate", "AppointmentDate")
            )
        },
        {
            label: "Time",
            keys: ["appointmentTime", "AppointmentTime"]
        },
        {
            label: "Status",
            render: a => {
                const status = field(a, "status", "Status");

                return (
                    <span className={`status ${statusClass(status)}`}>
                        {status || "Unknown"}
                    </span>
                );
            }
        }
    ];

    // Patient table columns
    const patientColumns = [
        {
            label: "Patient ID",
            keys: ["patientId", "PatientId"]
        },
        {
            label: "Patient Name",
            keys: ["fullName", "FullName"]
        },
        {
            label: "Phone",
            keys: ["phone", "Phone"]
        },
        {
            label: "Email",
            keys: ["email", "Email"]
        },
        {
            label: "Gender",
            keys: ["gender", "Gender"]
        },
        {
            label: "Age",
            keys: ["age", "Age"]
        },
        {
            label: "Address",
            keys: ["address", "Address"]
        }
    ];

    // Doctor table columns
    const doctorColumns = [
        {
            label: "Doctor ID",
            keys: ["id", "doctorid", "doctorId"]
        },
        {
            label: "Doctor Name",
            keys: ["name", "doctorname", "doctorName"]
        },
        {
            label: "Department",
            keys: ["department", "doctordepartment", "doctorDepartment"]
        }
    ];

    return (
        <div className="admin-layout">

            {/* SIDEBAR */}

            <aside className={`sidebar ${sidebarOpen ? "show-sidebar" : ""}`}>

                <div className="sidebar-logo">
                    <div className="logo-icon">
                        <Activity size={25} />
                    </div>

                    <div>
                        <h2>Medicare</h2>
                        <span>Clinic Management</span>
                    </div>

                    <button
                        className="close-sidebar"
                        onClick={() => setSidebarOpen(false)}
                    >
                        <X />
                    </button>
                </div>

                <p className="menu-heading">MAIN MENU</p>

                <nav className="sidebar-menu">
                    {menuItems.map(item => {
                        const Icon = item.icon;

                        return (
                            <button
                                key={item.name}
                                className={`menu-item ${
                                    activePage === item.name ? "active" : ""
                                }`}
                                onClick={() => handleMenuClick(item.name)}
                            >
                                <Icon size={20} />
                                <span>{item.name}</span>
                            </button>
                        );
                    })}
                </nav>

                <div className="sidebar-bottom">
                    <div className="admin-profile">
                        <div className="profile-avatar">
                            {getInitials(user?.username || "Admin")}
                        </div>

                        <div>
                            <h4>{user?.username || "Admin"}</h4>
                            <span>Administrator</span>
                        </div>
                    </div>

                    <button className="logout-btn" onClick={logout}>
                        <LogOut size={19} />
                        Logout
                    </button>
                </div>

            </aside>

            {/* MOBILE OVERLAY */}

            {sidebarOpen && (
                <div
                    className="sidebar-overlay"
                    onClick={() => setSidebarOpen(false)}
                />
            )}

            {/* MAIN CONTENT */}

            <main className="main-content">

                {/* TOP NAVBAR */}

                <header className="top-navbar">

                    <div className="nav-left">

                        <button
                            className="mobile-menu"
                            onClick={() => setSidebarOpen(true)}
                        >
                            <Menu />
                        </button>

                        <div>
                            <h2>{activePage}</h2>
                            <p>
                                Welcome back, {user?.username || "Admin"}!
                            </p>
                        </div>

                    </div>

                    <div className="nav-right">

                        <div className="search-box">
                            <Search size={18} />
                            <input
                                placeholder="Search anything..."
                                value={searchText}
                                onChange={e => setSearchText(e.target.value)}
                            />
                        </div>

                        <button className="notification-btn">
                            <Bell size={21} />
                            <span />
                        </button>

                        <div className="nav-avatar">
                            {getInitials(user?.username || "Admin")}
                        </div>

                    </div>

                </header>

                {/* DASHBOARD */}

                {activePage === "Dashboard" && (

                    <section className="dashboard-body">

                        <div className="welcome-section">
                            <div>
                                <h1>
                                    Good to see you, {user?.username || "Admin"}! 👋
                                </h1>

                                <p>
                                    Here is what's happening in your clinic today.
                                </p>
                            </div>

                            <button
                                className="primary-btn"
                                onClick={refreshDashboard}
                                disabled={loading}
                            >
                                <RefreshCw
                                    size={18}
                                    className={loading ? "spin" : ""}
                                />
                                {loading ? "Refreshing..." : "Refresh Dashboard"}
                            </button>
                        </div>

                        <ErrorBox
                            message={dashboardError}
                            retry={refreshDashboard}
                        />

                        <div className="stats-grid">

                            <div className="stat-card">
                                <div className="stat-top">
                                    <div className="stat-icon blue">
                                        <Users />
                                    </div>
                                    <span className="stat-change">
                                        SQL Server
                                    </span>
                                </div>

                                <p>Total Patients</p>
                                <h2>{patientLoading ? "..." : totalPatients.toLocaleString("en-IN")}</h2>
                                <span className="stat-description">
                                    Registered patients
                                </span>
                            </div>

                            <div className="stat-card">
                                <div className="stat-top">
                                    <div className="stat-icon purple">
                                        <CalendarDays />
                                    </div>
                                    <span className="stat-change">
                                        SQL Server
                                    </span>
                                </div>

                                <p>Appointments</p>
                                <h2>{appointmentLoading ? "..." : totalAppointments.toLocaleString("en-IN")}</h2>
                                <span className="stat-description">
                                    Total appointments
                                </span>
                            </div>

                            <div className="stat-card">
                                <div className="stat-top">
                                    <div className="stat-icon green">
                                        <Stethoscope />
                                    </div>
                                    <span className="stat-change">
                                        SQL Server
                                    </span>
                                </div>

                                <p>Available Doctors</p>
                                <h2>{doctorLoading ? "..." : totalDoctors.toLocaleString("en-IN")}</h2>
                                <span className="stat-description">
                                    Registered doctors
                                </span>
                            </div>

                            <div className="stat-card">
                                <div className="stat-top">
                                    <div className="stat-icon orange">
                                        <Clock />
                                    </div>
                                    <span className="stat-change">
                                        Pending
                                    </span>
                                </div>

                                <p>Pending Appointments</p>
                                <h2>{appointmentLoading ? "..." : pendingAppointments.toLocaleString("en-IN")}</h2>
                                <span className="stat-description">
                                    Awaiting confirmation
                                </span>
                            </div>

                        </div>

                        <div className="content-grid">

                            {/* RECENT APPOINTMENTS */}

                            <div className="content-card appointments-card">

                                <div className="card-heading">
                                    <div>
                                        <h3>Recent Appointments</h3>
                                        <p>Latest patient appointments from SQL Server</p>
                                    </div>

                                    <button
                                        className="view-all"
                                        onClick={() => handleMenuClick("Appointments")}
                                    >
                                        View All <ArrowUpRight size={16} />
                                    </button>
                                </div>

                                {appointmentLoading ? (
                                    <div className="empty-state">
                                        <RefreshCw className="spin" />
                                        Loading appointments...
                                    </div>
                                ) : appointmentError ? (
                                    <ErrorBox
                                        message={appointmentError}
                                        retry={getAppointments}
                                    />
                                ) : (
                                    <div className="table-wrapper">
                                        <table>
                                            <thead>
                                                <tr>
                                                    <th>Patient</th>
                                                    <th>Doctor</th>
                                                    <th>Date</th>
                                                    <th>Status</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                                {recentAppointments.map((a, index) => {
                                                    const patient = field(
                                                        a,
                                                        "patientName",
                                                        "PatientName"
                                                    );

                                                    const status = field(
                                                        a,
                                                        "status",
                                                        "Status"
                                                    );

                                                    return (
                                                        <tr key={
                                                            field(a, "appointmentId", "AppointmentId") || index
                                                        }>
                                                            <td>
                                                                <div className="patient-name">
                                                                    <div className="patient-avatar">
                                                                        {getInitials(patient)}
                                                                    </div>
                                                                    <span>{patient || "-"}</span>
                                                                </div>
                                                            </td>

                                                            <td>
                                                                {field(a, "doctorName", "DoctorName") || "-"}
                                                            </td>

                                                            <td>
                                                                {formatDate(
                                                                    field(a, "appointmentDate", "AppointmentDate")
                                                                )}
                                                            </td>

                                                            <td>
                                                                <span className={`status ${statusClass(status)}`}>
                                                                    {status || "Unknown"}
                                                                </span>
                                                            </td>
                                                        </tr>
                                                    );
                                                })}

                                                {recentAppointments.length === 0 && (
                                                    <tr>
                                                        <td colSpan="4" className="no-data">
                                                            No appointments available.
                                                        </td>
                                                    </tr>
                                                )}
                                            </tbody>
                                        </table>
                                    </div>
                                )}

                            </div>

                            {/* QUICK ACTIONS */}

                            <div className="content-card quick-card">

                                <h3>Quick Actions</h3>
                                <p>Manage your clinic easily</p>

                                <button
                                    className="quick-action"
                                    onClick={() => handleMenuClick("Patients")}
                                >
                                    <div className="quick-icon blue">
                                        <UserRound />
                                    </div>

                                    <span>
                                        <strong>View Patients</strong>
                                        <small>See registered patients</small>
                                    </span>

                                    <ArrowUpRight size={18} />
                                </button>

                                <button
                                    className="quick-action"
                                    onClick={() => handleMenuClick("Appointments")}
                                >
                                    <div className="quick-icon purple">
                                        <CalendarDays />
                                    </div>

                                    <span>
                                        <strong>View Appointments</strong>
                                        <small>Manage appointments</small>
                                    </span>

                                    <ArrowUpRight size={18} />
                                </button>

                                <button
                                    className="quick-action"
                                    onClick={() => handleMenuClick("Doctors")}
                                >
                                    <div className="quick-icon green">
                                        <Stethoscope />
                                    </div>

                                    <span>
                                        <strong>View Doctors</strong>
                                        <small>See registered doctors</small>
                                    </span>

                                    <ArrowUpRight size={18} />
                                </button>

                                <button
                                    className="quick-action"
                                    onClick={() => handleMenuClick("Reports")}
                                >
                                    <div className="quick-icon orange">
                                        <FileText />
                                    </div>

                                    <span>
                                        <strong>View Reports</strong>
                                        <small>Check clinic reports</small>
                                    </span>

                                    <ArrowUpRight size={18} />
                                </button>

                            </div>

                        </div>

                        {/* BOTTOM INFORMATION */}

                        <div className="bottom-banner">
                            <div className="banner-icon">
                                <CheckCircle size={26} />
                            </div>

                            <div>
                                <h3>Clinic Management System</h3>
                                <p>
                                    Manage your patients, doctors and appointments
                                    from one place.
                                </p>
                            </div>

                            <span className="role-badge">
                                {user?.role || "Admin"}
                            </span>
                        </div>

                    </section>
                )}

                {/* PATIENTS PAGE */}

                {activePage === "Patients" && (

                    <section className="dashboard-body">

                        <div className="welcome-section">
                            <div>
                                <h1>Patients List</h1>
                                <p>All registered patients from SQL Server.</p>
                            </div>

                            <button
                                className="primary-btn"
                                onClick={getPatients}
                                disabled={patientLoading}
                            >
                                <RefreshCw size={18} />
                                Refresh Patients
                            </button>
                        </div>

                        <div className="stats-grid">
                            <div className="stat-card">
                                <div className="stat-icon blue">
                                    <Users />
                                </div>
                                <p>Total Registered Patients</p>
                                <h2>{patients.length}</h2>
                                <span className="stat-description">
                                    Database records
                                </span>
                            </div>
                        </div>

                        <ErrorBox
                            message={patientError}
                            retry={getPatients}
                        />

                        <div className="card-heading">
                            <div>
                                <h3>Registered Patients</h3>
                                <p>Patient information from database</p>
                            </div>
                            <span className="role-badge">
                                Total: {filteredPatients.length}
                            </span>
                        </div>

                        <DataTable
                            columns={patientColumns}
                            data={filteredPatients}
                            loading={patientLoading}
                            error={patientError}
                            retry={getPatients}
                            emptyMessage="No patients found."
                        />

                    </section>
                )}

                {/* DOCTORS PAGE */}

                {activePage === "Doctors" && (

                    <section className="dashboard-body">

                        <div className="welcome-section">
                            <div>
                                <h1>Doctors List</h1>
                                <p>All registered doctors from SQL Server.</p>
                            </div>

                            <button
                                className="primary-btn"
                                onClick={getDoctors}
                                disabled={doctorLoading}
                            >
                                <RefreshCw size={18} />
                                Refresh Doctors
                            </button>
                        </div>

                        <div className="stats-grid">
                            <div className="stat-card">
                                <div className="stat-icon green">
                                    <Stethoscope />
                                </div>
                                <p>Total Registered Doctors</p>
                                <h2>{doctors.length}</h2>
                                <span className="stat-description">
                                    Database records
                                </span>
                            </div>
                        </div>

                        <ErrorBox
                            message={doctorError}
                            retry={getDoctors}
                        />

                        <div className="card-heading">
                            <div>
                                <h3>Registered Doctors</h3>
                                <p>Doctor information from database</p>
                            </div>
                            <span className="role-badge">
                                Total: {filteredDoctors.length}
                            </span>
                        </div>

                        <DataTable
                            columns={doctorColumns}
                            data={filteredDoctors}
                            loading={doctorLoading}
                            error={doctorError}
                            retry={getDoctors}
                            emptyMessage="No doctors found."
                        />

                    </section>
                )}

                {/* APPOINTMENTS PAGE */}

                {activePage === "Appointments" && (

                    <section className="dashboard-body">

                        <div className="welcome-section">
                            <div>
                                <h1>Appointments List</h1>
                                <p>Manage all clinic appointments.</p>
                            </div>

                            <button
                                className="primary-btn"
                                onClick={getAppointments}
                                disabled={appointmentLoading}
                            >
                                <RefreshCw size={18} />
                                Refresh Appointments
                            </button>
                        </div>

                        <div className="stats-grid">

                            <div className="stat-card">
                                <div className="stat-icon purple">
                                    <CalendarDays />
                                </div>
                                <p>Total Appointments</p>
                                <h2>{appointments.length}</h2>
                            </div>

                            <div className="stat-card">
                                <div className="stat-icon orange">
                                    <Clock />
                                </div>
                                <p>Pending</p>
                                <h2>{pendingAppointments}</h2>
                            </div>

                            <div className="stat-card">
                                <div className="stat-icon green">
                                    <CheckCircle />
                                </div>
                                <p>Confirmed</p>
                                <h2>{confirmedAppointments}</h2>
                            </div>

                            <div className="stat-card">
                                <div className="stat-icon blue">
                                    <X />
                                </div>
                                <p>Cancelled</p>
                                <h2>{cancelledAppointments}</h2>
                            </div>

                        </div>

                        <ErrorBox
                            message={appointmentError}
                            retry={getAppointments}
                        />

                        <div className="card-heading">
                            <div>
                                <h3>All Appointments</h3>
                                <p>Appointment information from SQL Server</p>
                            </div>
                            <span className="role-badge">
                                Total: {filteredAppointments.length}
                            </span>
                        </div>

                        <DataTable
                            columns={appointmentColumns}
                            data={filteredAppointments}
                            loading={appointmentLoading}
                            error={appointmentError}
                            retry={getAppointments}
                            emptyMessage="No appointments found."
                        />

                    </section>
                )}

                {/* REPORTS PAGE */}

                {activePage === "Reports" && (

                    <section className="dashboard-body">

                        <div className="welcome-section">
                            <div>
                                <h1>Clinic Reports</h1>
                                <p>Appointment statistics from SQL Server data.</p>
                            </div>

                            <button
                                className="primary-btn"
                                onClick={getAppointments}
                                disabled={appointmentLoading}
                            >
                                <RefreshCw size={18} />
                                Refresh Reports
                            </button>
                        </div>

                        <ErrorBox
                            message={appointmentError}
                            retry={getAppointments}
                        />

                        <div className="stats-grid">

                            <div className="stat-card">
                                <div className="stat-icon blue">
                                    <CalendarDays />
                                </div>
                                <p>Total Appointments</p>
                                <h2>{appointments.length}</h2>
                            </div>

                            <div className="stat-card">
                                <div className="stat-icon green">
                                    <CheckCircle />
                                </div>
                                <p>Confirmed</p>
                                <h2>{confirmedAppointments}</h2>
                            </div>

                            <div className="stat-card">
                                <div className="stat-icon orange">
                                    <Clock />
                                </div>
                                <p>Pending</p>
                                <h2>{pendingAppointments}</h2>
                            </div>

                            <div className="stat-card">
                                <div className="stat-icon purple">
                                    <X />
                                </div>
                                <p>Cancelled</p>
                                <h2>{cancelledAppointments}</h2>
                            </div>

                        </div>

                        <div className="content-card">
                            <h3>Appointment Status Report</h3>

                            {[
                                {
                                    name: "Confirmed",
                                    count: confirmedAppointments,
                                    color: "green"
                                },
                                {
                                    name: "Pending",
                                    count: pendingAppointments,
                                    color: "orange"
                                },
                                {
                                    name: "Cancelled",
                                    count: cancelledAppointments,
                                    color: "red"
                                }
                            ].map(item => (
                                <div className="report-row" key={item.name}>
                                    <div className="report-row-heading">
                                        <strong>{item.name}</strong>
                                        <span>{item.count}</span>
                                    </div>

                                    <div className="report-track">
                                        <div
                                            className={item.color}
                                            style={{
                                                width: appointments.length
                                                    ? `${item.count / appointments.length * 100}%`
                                                    : "0%"
                                            }}
                                        />
                                    </div>
                                </div>
                            ))}
                        </div>

                    </section>
                )}

                {/* SETTINGS PAGE */}

                {activePage === "Settings" && (

                    <section className="dashboard-body">

                        <div className="content-card settings-card">
                            <div className="stat-icon blue">
                                <Settings />
                            </div>

                            <h2>Admin Settings</h2>

                            <p>
                                Logged in as: {user?.username || "Admin"}
                            </p>

                            <p>
                                Role: {user?.role || "Administrator"}
                            </p>

                            <button
                                className="logout-btn settings-logout"
                                onClick={logout}
                            >
                                <LogOut size={18} />
                                Logout
                            </button>
                        </div>

                    </section>
                )}

            </main>

        </div>
    );
}

export default AdminHome;
