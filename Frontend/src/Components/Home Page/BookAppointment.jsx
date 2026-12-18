
import { useEffect, useState } from "react";
import axios from "axios";
import { useNavigate } from "react-router-dom";
import './BookAppoinment.css';

const api = axios.create({
    baseURL: "https://localhost:7117/api"
});

function BookAppointment() {
    const navigate = useNavigate();

    const [doctors, setDoctors] = useState([]);
    const [loadingDoctors, setLoadingDoctors] = useState(true);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    const storedUser = JSON.parse(
        sessionStorage.getItem("user") || "{}"
    );

    const username = storedUser.username || "";
    const patientId = storedUser.patientId || "";
    const patientName = storedUser.fullName || storedUser.name || "";

    const [form, setForm] = useState({
        doctorId: "",
        appointmentDate: "",
        appointmentTime: "",
        reason: ""
    });

    const token = sessionStorage.getItem("token");

    // Fetch all doctors
    useEffect(() => {
        const fetchDoctors = async () => {
            try {
                const response = await api.get("/Doctor/getdata", {
                    headers: {
                        Authorization: `Bearer ${token}`
                    }
                });

                setDoctors(response.data);
            } catch (err) {
                console.error("Doctor fetch error:", err);
                setError("Unable to load doctors.");
            } finally {
                setLoadingDoctors(false);
            }
        };

        fetchDoctors();
    }, [token]);

    // Handle inputs
    const handleChange = (e) => {
        const { name, value } = e.target;

        setForm((prev) => ({
            ...prev,
            [name]: value
        }));
    };

    // Book appointment
    const handleSubmit = async (e) => {
        e.preventDefault();

        setError("");
        setMessage("");
        setLoading(true);

        try {
            if (!token) {
                setError("Login session expired. Please login again.");
                return;
            }

            if (!form.doctorId) {
                setError("Please select a doctor.");
                return;
            }

            // PatientId and patientName are NOT sent.
            // Backend identifies the patient from JWT.
            const response = await api.post(
                "/Appointment/book",
                {
                    doctorId: form.doctorId,
                    appointmentDate: form.appointmentDate,
                    appointmentTime: form.appointmentTime,
                    reason: form.reason.trim()
                },
                {
                    headers: {
                        Authorization: `Bearer ${token}`
                    }
                }
            );

            const appointmentId =
                response.data.appointmentId ??
                response.data.AppointmentId ??
                response.data.id ??
                "Created";

            setMessage(
                `Appointment booked successfully! Appointment ID: ${appointmentId}`
            );

            // Keep the existing session.
            // Do NOT remove token or user.

            navigate("/customer-home", {
                replace: true,
                state: {
                    appointmentBooked: true,
                    appointmentId: appointmentId
                }
            });

        } catch (err) {
            console.error("Booking error:", err);

            setError(
                err.response?.data?.message ||
                err.response?.data ||
                "Appointment booking failed."
            );
        } finally {
            setLoading(false);
        }
    };

    const today = new Date().toISOString().split("T")[0];

    return (
        <div className="booking-container">
            <div className="booking-card">

                <div className="booking-header">
                    <h2>Book Appointment</h2>
                    <p>
                        Schedule your appointment with our doctors
                    </p>
                </div>

                <form onSubmit={handleSubmit}>

                    {/* Appointment ID */}
                    <div className="form-group">
                        <label>Appointment ID</label>
                        <input
                            type="text"
                            value="Automatically Generated"
                            disabled
                        />
                    </div>

                    {/* Patient ID */}
                    <div className="form-group">
                        <label>Patient ID</label>
                        <input
                            type="text"
                            value={
                                patientId
                                    ? patientId
                                    : "Linked to your account"
                            }
                            disabled
                        />
                    </div>

                    {/* Patient Name */}
                    <div className="form-group">
                        <label>Patient Name</label>
                        <input
                            type="text"
                            value={
                                patientName ||
                                username ||
                                "Logged-in Patient"
                            }
                            disabled
                        />
                    </div>

                    {/* Username */}
                    <div className="form-group">
                        <label>Username</label>
                        <input
                            type="text"
                            value={username}
                            disabled
                        />
                    </div>

                    {/* Doctor */}
                    <div className="form-group">
                        <label>Select Doctor</label>

                        <select
                            name="doctorId"
                            value={form.doctorId}
                            onChange={handleChange}
                            required
                        >
                            <option value="">
                                {loadingDoctors
                                    ? "Loading doctors..."
                                    : "Choose Doctor"}
                            </option>

                            {doctors.map((doctor, index) => {
                                const id =
                                    doctor.id ??
                                    doctor.doctorid ??
                                    doctor.doctorId;

                                const name =
                                    doctor.name ??
                                    doctor.doctorname ??
                                    doctor.doctorName;

                                const department =
                                    doctor.department ??
                                    doctor.doctordepartment ??
                                    doctor.doctorDepartment;

                                return (
                                    <option
                                        key={id ?? index}
                                        value={id}
                                    >
                                        {id} - {name} (
                                        {department})
                                    </option>
                                );
                            })}
                        </select>
                    </div>

                    {/* Date */}
                    <div className="form-group">
                        <label>Appointment Date</label>

                        <input
                            type="date"
                            name="appointmentDate"
                            min={today}
                            value={form.appointmentDate}
                            onChange={handleChange}
                            required
                        />
                    </div>

                    {/* Time */}
                    <div className="form-group">
                        <label>Appointment Time</label>

                        <input
                            type="time"
                            name="appointmentTime"
                            value={form.appointmentTime}
                            onChange={handleChange}
                            required
                        />
                    </div>

                    {/* Reason */}
                    <div className="form-group">
                        <label>Reason for Appointment</label>

                        <textarea
                            name="reason"
                            placeholder="Enter your health problem..."
                            value={form.reason}
                            onChange={handleChange}
                            rows={4}
                            required
                        />
                    </div>

                    {/* Status */}
                    <div className="form-group">
                        <label>Appointment Status</label>

                        <input
                            type="text"
                            value="Pending"
                            disabled
                        />
                    </div>

                    {/* Error */}
                    {error && (
                        <div className="booking-error">
                            {error}
                        </div>
                    )}

                    {/* Message */}
                    {message && (
                        <div className="booking-message">
                            {message}
                        </div>
                    )}

                    <button
                        type="submit"
                        className="booking-btn"
                        disabled={loading || loadingDoctors}
                    >
                        {loading
                            ? "Booking Appointment..."
                            : "Book Appointment"}
                    </button>

                    <button
                        type="button"
                        className="back-btn"
                        onClick={() => navigate("/customer-home")}
                    >
                        Back to Dashboard
                    </button>

                </form>
            </div>
        </div>
    );
}

export default BookAppointment;
