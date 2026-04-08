import { useEffect, useRef, useState } from "react";
import { jwtDecode } from "jwt-decode";
import { useNavigate, Outlet } from "react-router-dom";
import SidebarItem from "../components/SideBarItem";


type TokenType = {
  name?: string;
  email?: string;
};

const DashboardLayout = () => { 
  const [open, setOpen] = useState(false);

  const navigate = useNavigate();
  const dropdownRef = useRef<HTMLDivElement | null>(null);

  const handleLogout = () => {
    localStorage.removeItem("token");
    navigate("/");
  };

  const getInitials = (name: string) => {
    if (!name) return "U";
    const parts = name.split(" ");
    if (parts.length === 1) return parts[0][0].toUpperCase();
    return (parts[0][0] + parts[1][0]).toUpperCase();
  };

  const token = localStorage.getItem("token");

let userName = "User";

if (token) {
  try {
    const decoded = jwtDecode<TokenType>(token);
    userName = decoded.name ?? decoded.email ?? "User";
  } catch {
    userName = "User";
  }
}

  // Outside click
  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (
        dropdownRef.current &&
        !dropdownRef.current.contains(event.target as Node)
      ) {
        setOpen(false);
      }
    };

    document.addEventListener("mousedown", handleClickOutside);
    return () =>
      document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  return (
    <div className="h-screen flex">
      {/* Sidebar */}
      <div className="w-64 bg-gray-900 text-white p-5">
        <h1 className="text-xl font-bold mb-8">PM Tool</h1>

        <ul className="space-y-4">
  <SidebarItem to="/dashboard" label="Dashboard" />
  <SidebarItem to="/projects" label="Projects" />
  <SidebarItem to="/tasks" label="Tasks" />
</ul>
      </div>

      {/* Main */}
      <div className="flex-1 bg-gray-100">
        {/* Header */}
        <div className="bg-white shadow-md px-6 py-4 mb-6 flex justify-between items-center">
          <h2 className="text-lg font-semibold">Dashboard</h2>

          <div className="relative" ref={dropdownRef}>
            <div
              onClick={() => setOpen(!open)}
              className="flex items-center gap-2 cursor-pointer"
            >
              <span>{userName}</span>
              <div className="w-8 h-8 bg-blue-500 text-white rounded-full flex items-center justify-center text-sm font-semibold">
                {getInitials(userName)}
              </div>
            </div>

            {open && (
              <div className="absolute right-0 mt-2 w-32 bg-white shadow rounded">
                <button
                  onClick={handleLogout}
                  className="w-full px-4 py-2 hover:bg-gray-100"
                >
                  Logout
                </button>
              </div>
            )}
          </div>
        </div>

        {/* Dynamic Content */}
        <Outlet />
      </div>
    </div>
  );
};

export default DashboardLayout;