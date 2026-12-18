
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
