
// import { useNavigate } from "react-router-dom";

// function GuestHome() {

//     const navigate = useNavigate();

//     return (
//         <div className="home-container">

//             <h1>Welcome to Clinic Management System</h1>

//             <p>
//                 Your health is our priority.
//             </p>

//             <button onClick={() => navigate("/")}>
//                 Login
//             </button>

//         </div>
//     );
// }

// export default GuestHome;


import { useNavigate } from "react-router-dom";
import {
  Activity,
  Heart,
  Stethoscope,
  CalendarDays,
  ShieldCheck,
  Clock,
  MapPin,
  Phone,
  ArrowRight,
  CheckCircle,
  Menu,
  X,
  UserRound,
  Star
} from "lucide-react";

import { useState } from "react";
import "./GuestHome.css";

function GuestHome() {

  const navigate = useNavigate();
  const [menuOpen, setMenuOpen] = useState(false);

  const services = [
    {
      icon: Stethoscope,
      title: "General Consultation",
      description: "Get professional medical advice from experienced doctors."
    },
    {
      icon: Heart,
      title: "Cardiology",
      description: "Complete heart health checkups and expert cardiac care."
    },
    {
      icon: Activity,
      title: "Health Checkup",
      description: "Regular health screenings to keep you healthy."
    },
    {
      icon: ShieldCheck,
      title: "Emergency Care",
      description: "Timely medical assistance when you need it most."
    }
  ];

  const doctors = [
    {
      name: "Dr. Sharma",
      specialization: "General Physician",
      experience: "10+ Years Experience",
      initials: "DS"
    },
    {
      name: "Dr. Verma",
      specialization: "Cardiologist",
      experience: "8+ Years Experience",
      initials: "DV"
    },
    {
      name: "Dr. Gupta",
      specialization: "Dermatologist",
      experience: "12+ Years Experience",
      initials: "DG"
    }
  ];

  const closeMenu = () => setMenuOpen(false);

  return (
    <div className="guest-page">

      {/* Navbar */}

      <header className="guest-navbar">

        <div className="guest-brand">
          <div className="guest-brand-icon">
            <Activity size={26} />
          </div>

          <div>
            <h2>MediCare</h2>
            <span>Clinic Management System</span>
          </div>
        </div>

        <button
          className="guest-mobile-menu"
          onClick={() => setMenuOpen(!menuOpen)}
        >
          {menuOpen ? <X /> : <Menu />}
        </button>

        <nav className={`guest-nav-links ${menuOpen ? "guest-nav-open" : ""}`}>
          <a href="#home" onClick={closeMenu}>Home</a>
          <a href="#about" onClick={closeMenu}>About Us</a>
          <a href="#services" onClick={closeMenu}>Services</a>
          <a href="#doctors" onClick={closeMenu}>Doctors</a>
          <a href="#contact" onClick={closeMenu}>Contact</a>

          <button
            className="guest-mobile-login"
            onClick={() => navigate("/")}
          >
            Login <ArrowRight size={17} />
          </button>
        </nav>

        <div className="guest-nav-actions">
          <button
            className="guest-login-btn"
            onClick={() => navigate("/")}
          >
            Login
          </button>

          <button
            className="guest-register-btn"
            onClick={() => navigate("/register")}
          >
            Register
          </button>
        </div>

      </header>

      {/* Hero Section */}

      <section className="guest-hero" id="home">

        <div className="guest-hero-content">

          <div className="guest-hero-label">
            <Heart size={15} />
            YOUR HEALTH, OUR PRIORITY
          </div>

          <h1>
            Quality Healthcare
            <br />
            <span>For A Better Life.</span>
          </h1>

          <p>
            Your health deserves the best care. Connect with
            experienced doctors, explore healthcare services
            and take the first step towards a healthier life.
          </p>

          <div className="guest-hero-buttons">

            <button
              className="hero-primary-btn"
              onClick={() => navigate("/")}
            >
              Book An Appointment
              <ArrowRight size={18} />
            </button>

            <a href="#services" className="hero-secondary-btn">
              Explore Services
            </a>

          </div>

          <div className="guest-hero-features">

            <div>
              <CheckCircle size={17} />
              Expert Doctors
            </div>

            <div>
              <CheckCircle size={17} />
              Quality Care
            </div>

            <div>
              <CheckCircle size={17} />
              Patient First
            </div>

          </div>

        </div>

        <div className="guest-hero-visual">

          <img
            src="https://images.unsplash.com/photo-1559839734-2b71ea197ec2?w=900&auto=format&fit=crop"
            alt="Medical professional"
          />

          <div className="hero-floating-card">
            <div className="floating-icon">
              <ShieldCheck size={24} />
            </div>

            <div>
              <h4>Trusted Healthcare</h4>
              <p>Your health is in safe hands</p>
            </div>
          </div>

        </div>

      </section>

      {/* Statistics */}

      <section className="guest-stats">

        <div>
          <h2>24/7</h2>
          <p>Healthcare Support</p>
        </div>

        <div>
          <h2>Expert</h2>
          <p>Medical Professionals</p>
        </div>

        <div>
          <h2>Modern</h2>
          <p>Medical Facilities</p>
        </div>

        <div>
          <h2>Patient</h2>
          <p>Focused Care</p>
        </div>

      </section>

      {/* About */}

      <section className="guest-about section-padding" id="about">

        <div className="about-image">
          <img
            src="https://images.unsplash.com/photo-1576091160399-112ba8d25d1d?w=900&auto=format&fit=crop"
            alt="Healthcare professionals"
          />

          <div className="about-experience">
            <Heart size={25} />
            <h3>Your Health</h3>
            <p>Comes First</p>
          </div>
        </div>

        <div className="about-content">

          <span className="section-label">ABOUT OUR CLINIC</span>

          <h2>
            We Care About
            <span> Your Health.</span>
          </h2>

          <p>
            Welcome to MediCare Clinic Management System.
            We aim to make healthcare more accessible,
            convenient and patient-friendly.
          </p>

          <p>
            Our platform helps patients discover medical
            services, connect with doctors and manage their
            healthcare appointments easily.
          </p>

          <div className="about-points">

            <div>
              <CheckCircle />
              Professional Healthcare Services
            </div>

            <div>
              <CheckCircle />
              Easy Appointment Management
            </div>

            <div>
              <CheckCircle />
              Secure Patient Information
            </div>

          </div>

          <button
            className="about-btn"
            onClick={() => navigate("/")}
          >
            Get Started <ArrowRight size={17} />
          </button>

        </div>

      </section>

      {/* Services */}

      <section className="guest-services section-padding" id="services">

        <div className="section-heading">
          <span className="section-label">OUR SERVICES</span>
          <h2>Healthcare Services We Provide</h2>
          <p>
            Explore our healthcare services designed to support
            your health and well-being.
          </p>
        </div>

        <div className="service-grid">

          {services.map((service, index) => {
            const Icon = service.icon;

            return (
              <div className="service-card" key={index}>

                <div className="service-icon">
                  <Icon size={30} />
                </div>

                <h3>{service.title}</h3>

                <p>{service.description}</p>

                <button onClick={() => navigate("/")}>
                  Learn More <ArrowRight size={16} />
                </button>

              </div>
            );
          })}

        </div>

      </section>

      {/* Doctors */}

      <section className="guest-doctors section-padding" id="doctors">

        <div className="section-heading">
          <span className="section-label">OUR SPECIALISTS</span>
          <h2>Meet Our Doctors</h2>
          <p>
            Dedicated professionals committed to providing
            quality healthcare.
          </p>
        </div>

        <div className="doctor-grid">

          {doctors.map((doctor, index) => (
            <div className="guest-doctor-card" key={index}>

              <div className={`guest-doctor-avatar doctor-color-${index}`}>
                <UserRound size={55} />
              </div>

              <h3>{doctor.name}</h3>

              <p className="doctor-specialization">
                {doctor.specialization}
              </p>

              <div className="doctor-experience">
                <Star size={15} />
                {doctor.experience}
              </div>

              <button onClick={() => navigate("/")}>
                Book Appointment <ArrowRight size={15} />
              </button>

            </div>
          ))}

        </div>

      </section>

      {/* Appointment Banner */}

      <section className="guest-appointment">

        <div>
          <span>TAKE THE FIRST STEP</span>

          <h2>
            Your Health Journey
            Starts Here.
          </h2>

          <p>
            Join us and take control of your healthcare.
            Book an appointment through our patient portal.
          </p>
        </div>

        <button onClick={() => navigate("/")}>
          Get Started Now <ArrowRight size={18} />
        </button>

      </section>

      {/* Contact */}

      <section className="guest-contact section-padding" id="contact">

        <div className="section-heading">
          <span className="section-label">CONTACT US</span>
          <h2>We're Here To Help You</h2>
          <p>Reach out to us for healthcare-related enquiries.</p>
        </div>

        <div className="contact-grid">

          <div className="contact-card">
            <div><Phone /></div>
            <h3>Call Us</h3>
            <p>Contact our clinic for assistance.</p>
            <span>+91 XXXXX XXXXX</span>
          </div>

          <div className="contact-card">
            <div><MapPin /></div>
            <h3>Visit Us</h3>
            <p>Visit our clinic for healthcare services.</p>
            <span>Your Clinic Address</span>
          </div>

          <div className="contact-card">
            <div><Clock /></div>
            <h3>Working Hours</h3>
            <p>Clinic availability and consultation.</p>
            <span>Monday - Saturday</span>
          </div>

        </div>

      </section>

      {/* Footer */}

      <footer className="guest-footer">

        <div className="footer-top">

          <div className="footer-brand">
            <div className="guest-brand-icon">
              <Activity size={25} />
            </div>

            <div>
              <h2>MediCare</h2>
              <span>Clinic Management System</span>
            </div>
          </div>

          <p>
            Making healthcare more accessible,
            convenient and patient-friendly.
          </p>

          <button onClick={() => navigate("/")}>
            Login to Your Account <ArrowRight size={16} />
          </button>

        </div>

        <div className="footer-bottom">
          © 2026 MediCare Clinic. All rights reserved.
        </div>

      </footer>

    </div>
  );
}

export default GuestHome;

