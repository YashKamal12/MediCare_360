
import { Navigate } from "react-router-dom";

function ProtectedRoute({ children, role }) {

    const token = sessionStorage.getItem("token");

    const user = JSON.parse(
        sessionStorage.getItem("user") || "null"
    );

    if (!token || !user) {
        return <Navigate to="/home" replace />;
    }

    if (user.role?.toLowerCase() !== role.toLowerCase()) {
        return <Navigate to="/home" replace />;
    }

    return children;
}

export default ProtectedRoute;
