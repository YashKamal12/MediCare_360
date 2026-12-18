
// import { useState } from "react";
// import axios from "axios";
// import { useNavigate } from "react-router-dom";

// function Login() {

//     const [username, setUsername] = useState("");
//     const [password, setPassword] = useState("");
//     const [error, setError] = useState("");

//     const navigate = useNavigate();

//     const handleLogin = async (e) => {
//         e.preventDefault();
//         setError("");

//         try {
//             const response = await axios.post(
//                 "https://localhost:7117/api/Login/logindata",
//                 {
//                     username: username.trim(),
//                     password: password
//                 }
//             );

//             console.log("Login Response:", response.data);

//             if (response.data.success && response.data.token) {

//                 const role = response.data.role
//                     ?.trim()
//                     .toLowerCase();

//                 // Store JWT token for this browser session
//                 sessionStorage.setItem(
//                     "token",
//                     response.data.token
//                 );

//                 // Store user information
//                 sessionStorage.setItem(
//                     "user",
//                     JSON.stringify({
//                         username: response.data.username,
//                         role: response.data.role
//                     })
//                 );

//                 if (role === "admin") {
//                     navigate("/admin-home");
//                 }
//                 else if (role === "customer") {
//                     navigate("/customer-home");
//                 }
//                 else {
//                     sessionStorage.clear();
//                     setError("Invalid User Role");
//                 }
//             }
//             else {
//                 setError("Token not received from API");
//             }

//         }
//         catch (err) {
//             console.log("Login Error:", err.response?.data);

//             setError(
//                 err.response?.data?.message ||
//                 "Invalid Username or Password"
//             );
//         }
//     };

//     return (
//         <div className="login-container">

//             <form
//                 onSubmit={handleLogin}
//                 className="login-box"
//             >

//                 <h2>Clinic Login</h2>

//                 <input
//                     type="text"
//                     placeholder="Enter Username"
//                     value={username}
//                     onChange={(e) => setUsername(e.target.value)}
//                     required
//                 />

//                 <input
//                     type="password"
//                     placeholder="Enter Password"
//                     value={password}
//                     onChange={(e) => setPassword(e.target.value)}
//                     required
//                 />

//                 {error && (
//                     <p className="error">{error}</p>
//                 )}

//                 <button type="submit">
//                     Login
//                 </button>

//             </form>

//         </div>
//     );
// }

// export default Login;




// import { useState } from "react";
// import axios from "axios";
// import { useNavigate } from "react-router-dom";
// import {
//     FaUser,
//     FaLock,
//     FaEye,
//     FaEyeSlash,
//     FaHeartbeat,
//     FaShieldAlt,
//     FaStethoscope
// } from "react-icons/fa";
// import "./Login.css";

// function Login() {

//     const [username, setUsername] = useState("");
//     const [password, setPassword] = useState("");
//     const [error, setError] = useState("");
//     const [showPassword, setShowPassword] = useState(false);
//     const [loading, setLoading] = useState(false);

//     const navigate = useNavigate();

//     const handleLogin = async (e) => {
//         e.preventDefault();
//         setError("");
//         setLoading(true);

//         try {
//             const response = await axios.post(
//                 "https://localhost:7117/api/Login/logindata",
//                 {
//                     username: username.trim(),
//                     password: password
//                 }
//             );

//             if (response.data.success && response.data.token) {

//                 const role = response.data.role
//                     ?.trim()
//                     .toLowerCase();

//                 if (role !== "admin" && role !== "customer") {
//                     setError("Invalid User Role");
//                     return;
//                 }

//                 sessionStorage.setItem(
//                     "token",
//                     response.data.token
//                 );

//                 sessionStorage.setItem(
//                     "user",
//                     JSON.stringify({
//                         username: response.data.username,
//                         role: response.data.role
//                     })
//                 );

//                 if (role === "admin") {
//                     navigate("/admin-home");
//                 } else {
//                     navigate("/customer-home");
//                 }

//             } else {
//                 setError("Token not received from API");
//             }

//         } catch (err) {
//             setError(
//                 err.response?.data?.message ||
//                 "Invalid Username or Password"
//             );
//         } finally {
//             setLoading(false);
//         }
//     };

//     return (
//         <div className="login-page">

//             {/* LEFT SECTION */}
//             <div className="login-left">

//                 <div className="brand">
//                     <div className="brand-icon">
//                         <FaHeartbeat />
//                     </div>
//                     <span>MedCare</span>
//                 </div>

//                 <div className="left-content">

//                     <div className="medical-icon">
//                         <FaStethoscope />
//                     </div>

//                     <h1>
//                         Your Health,<br />
//                         Our <span>Priority.</span>
//                     </h1>

//                     <p>
//                         Welcome to MedCare Clinic Management System.
//                         Manage your healthcare services with security,
//                         simplicity and care.
//                     </p>

//                     <div className="feature">
//                         <div className="feature-icon">
//                             <FaShieldAlt />
//                         </div>
//                         <div>
//                             <h4>Secure Access</h4>
//                             <p>Your information is protected.</p>
//                         </div>
//                     </div>

//                     <div className="feature">
//                         <div className="feature-icon">
//                             <FaHeartbeat />
//                         </div>
//                         <div>
//                             <h4>Quality Healthcare</h4>
//                             <p>Care that you can trust.</p>
//                         </div>
//                     </div>

//                 </div>

//                 <div className="left-footer">
//                     © 2026 MedCare Clinic. All rights reserved.
//                 </div>

//             </div>

//             {/* RIGHT SECTION */}
//             <div className="login-right">

//                 <div className="login-card">

//                     <div className="mobile-logo">
//                         <FaHeartbeat />
//                         <span>MedCare</span>
//                     </div>

//                     <div className="welcome-text">
//                         <span className="welcome-label">
//                             WELCOME BACK
//                         </span>

//                         <h2>Sign In</h2>

//                         <p>
//                             Please enter your details to access your account.
//                         </p>
//                     </div>

//                     <form onSubmit={handleLogin}>

//                         <label>Username</label>

//                         <div className="input-group">
//                             <FaUser className="input-icon" />

//                             <input
//                                 type="text"
//                                 placeholder="Enter your username"
//                                 value={username}
//                                 onChange={(e) => setUsername(e.target.value)}
//                                 required
//                             />
//                         </div>

//                         <label>Password</label>

//                         <div className="input-group">
//                             <FaLock className="input-icon" />

//                             <input
//                                 type={showPassword ? "text" : "password"}
//                                 placeholder="Enter your password"
//                                 value={password}
//                                 onChange={(e) => setPassword(e.target.value)}
//                                 required
//                             />

//                             <button
//                                 type="button"
//                                 className="eye-button"
//                                 onClick={() => setShowPassword(!showPassword)}
//                             >
//                                 {showPassword ? <FaEyeSlash /> : <FaEye />}
//                             </button>
//                         </div>

//                         {error && (
//                             <div className="error-message">
//                                 {error}
//                             </div>
//                         )}

//                         <button
//                             type="submit"
//                             className="login-button"
//                             disabled={loading}
//                         >
//                             {loading ? "Signing In..." : "Sign In"}
//                         </button>

//                     </form>

//                     <div className="secure-text">
//                         <FaShieldAlt />
//                         <span>Secure Login | Protected by JWT Authentication</span>
//                     </div>

//                 </div>

//             </div>

//         </div>
//     );
// }

// export default Login;



import { useState } from "react";
import axios from "axios";
import { useNavigate } from "react-router-dom";
import {
    FaUser,
    FaLock,
    FaEye,
    FaEyeSlash,
    FaHeartbeat,
    FaShieldAlt,
    FaStethoscope
} from "react-icons/fa";
import "./Login.css";

function Login() {

    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const [showPassword, setShowPassword] = useState(false);
    const [loading, setLoading] = useState(false);

    const navigate = useNavigate();

    const handleLogin = async (e) => {
        e.preventDefault();
        setError("");
        setLoading(true);

        try {
            const response = await axios.post(
                "https://localhost:7117/api/Login/logindata",
                {
                    username: username.trim(),
                    password: password
                }
            );

            const data = response.data;

            if (!data.success || !data.token) {
                setError("Token not received from API");
                return;
            }

            const role = data.role?.trim().toLowerCase();

            if (role !== "admin" && role !== "customer") {
                setError("Invalid User Role");
                return;
            }

            // Customer must have a Patient ID
            if (
                role === "customer" &&
                data.patientId == null
            ) {
                setError("Patient ID not received from API");
                return;
            }

            // Clear old user session
            sessionStorage.clear();

            // Store JWT token
            sessionStorage.setItem("token", data.token);

            // Store User Details
            const user = {
                username: data.username,
                role: data.role,
                patientId: data.patientId ?? null
            };

            sessionStorage.setItem(
    "user",
    JSON.stringify({
        username: response.data.username,
        role: response.data.role,
        patientId: response.data.patientId,
        fullName: response.data.fullName
    })
);

            // Store Patient ID for Customer
            if (role === "customer") {
                sessionStorage.setItem(
                    "patientId",
                    String(data.patientId)
                );
            }

            // Redirect based on role
            if (role === "admin") {
                navigate("/admin-home", { replace: true });
            }
            else if (role === "customer") {
                navigate("/customer-home", { replace: true });
            }

        } catch (err) {

            console.error("Login Error:", err);

            setError(
                err.response?.data?.message ||
                "Invalid Username or Password"
            );

        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="login-page">

            {/* LEFT SECTION */}
            <div className="login-left">

                <div className="brand">
                    <div className="brand-icon">
                        <FaHeartbeat />
                    </div>

                    <span>MedCare</span>
                </div>

                <div className="left-content">

                    <div className="medical-icon">
                        <FaStethoscope />
                    </div>

                    <h1>
                        Your Health,<br />
                        Our <span>Priority.</span>
                    </h1>

                    <p>
                        Welcome to MedCare Clinic Management System.
                        Manage your healthcare services with security,
                        simplicity and care.
                    </p>

                    <div className="feature">

                        <div className="feature-icon">
                            <FaShieldAlt />
                        </div>

                        <div>
                            <h4>Secure Access</h4>
                            <p>Your information is protected.</p>
                        </div>

                    </div>

                    <div className="feature">

                        <div className="feature-icon">
                            <FaHeartbeat />
                        </div>

                        <div>
                            <h4>Quality Healthcare</h4>
                            <p>Care that you can trust.</p>
                        </div>

                    </div>

                </div>

                <div className="left-footer">
                    © 2026 MedCare Clinic. All rights reserved.
                </div>

            </div>

            {/* RIGHT SECTION */}
            <div className="login-right">

                <div className="login-card">

                    <div className="mobile-logo">
                        <FaHeartbeat />
                        <span>MedCare</span>
                    </div>

                    <div className="welcome-text">

                        <span className="welcome-label">
                            WELCOME BACK
                        </span>

                        <h2>Sign In</h2>

                        <p>
                            Please enter your details to access your account.
                        </p>

                    </div>

                    <form onSubmit={handleLogin}>

                        <label>Username</label>

                        <div className="input-group">

                            <FaUser className="input-icon" />

                            <input
                                type="text"
                                placeholder="Enter your username"
                                value={username}
                                onChange={(e) =>
                                    setUsername(e.target.value)
                                }
                                required
                            />

                        </div>

                        <label>Password</label>

                        <div className="input-group">

                            <FaLock className="input-icon" />

                            <input
                                type={
                                    showPassword
                                        ? "text"
                                        : "password"
                                }
                                placeholder="Enter your password"
                                value={password}
                                onChange={(e) =>
                                    setPassword(e.target.value)
                                }
                                required
                            />

                            <button
                                type="button"
                                className="eye-button"
                                onClick={() =>
                                    setShowPassword(!showPassword)
                                }
                            >
                                {showPassword
                                    ? <FaEyeSlash />
                                    : <FaEye />
                                }
                            </button>

                        </div>

                        {error && (
                            <div className="error-message">
                                {error}
                            </div>
                        )}

                        <button
                            type="submit"
                            className="login-button"
                            disabled={loading}
                        >
                            {loading
                                ? "Signing In..."
                                : "Sign In"
                            }
                        </button>

                    </form>

                    <div className="secure-text">
                        <FaShieldAlt />

                        <span>
                            Secure Login | Protected by JWT Authentication
                        </span>
                    </div>

                </div>

            </div>

        </div>
    );
}

export default Login;