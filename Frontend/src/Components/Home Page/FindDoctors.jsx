
import { useEffect, useState } from "react";
import axios from "axios";
import { ArrowLeft, Stethoscope, Search } from "lucide-react";
import { useNavigate } from "react-router-dom";
import "./FindDoctors.css";

const API = "https://localhost:7117/api";

function FindDoctors() {
  const navigate = useNavigate();

  const [doctors, setDoctors] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [search, setSearch] = useState("");

  // Fetch doctors from existing API
  useEffect(() => {
    const fetchDoctors = async () => {
      try {
        setLoading(true);
        setError("");

        const response = await axios.get(
          `${API}/Doctor/getdata`
        );

        setDoctors(response.data);
      } catch (err) {
        console.error("Doctor API Error:", err);
        setError("Unable to load doctors. Please try again.");
      } finally {
        setLoading(false);
      }
    };

    fetchDoctors();
  }, []);

  // Search doctors by name or department
  const filteredDoctors = doctors.filter((doctor) => {
    const name = doctor.name || "";
    const department = doctor.department || "";

    return (
      name.toLowerCase().includes(search.toLowerCase()) ||
      department.toLowerCase().includes(search.toLowerCase())
    );
  });

  return (
    <div className="find-doctors-page">

      <div className="doctors-top">
        <button
          className="back-btn"
          onClick={() => navigate("/customer")}
        >
          <ArrowLeft size={18} />
          Back
        </button>

        <div>
          <h1>Find Doctors</h1>
          <p>Choose the right doctor for your healthcare needs.</p>
        </div>
      </div>

      <div className="doctor-search">
        <Search size={20} />

        <input
          type="text"
          placeholder="Search doctor or department..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>

      {loading ? (
        <div className="doctor-status">
          Loading doctors...
        </div>
      ) : error ? (
        <div className="doctor-error">
          {error}
        </div>
      ) : filteredDoctors.length === 0 ? (
        <div className="doctor-status">
          No doctors found.
        </div>
      ) : (
        <div className="doctors-grid">

          {filteredDoctors.map((doctor) => (
            <div className="doctor-card" key={doctor.id}>

              <div className="doctor-icon">
                <Stethoscope size={30} />
              </div>

              <div className="doctor-info">
                <h3>Dr. {doctor.name}</h3>

                <p>
                  {doctor.department}
                </p>
              </div>

            </div>
          ))}

        </div>
      )}

    </div>
  );
}

export default FindDoctors;
