import { Link, useLocation } from "react-router-dom";

type SidebarItemProps = {
  to: string;
  label: string;
};

const SidebarItem = ({ to, label }: SidebarItemProps) => {
  const location = useLocation();

  const isActive = location.pathname === to;

  return (
    <Link to={to}>
      <li
        className={`px-2 py-1 rounded cursor-pointer ${
          isActive
            ? "bg-gray-800 text-blue-400 font-semibold"
            : "hover:text-blue-400"
        }`}
      >
        {label}
      </li>
    </Link>
  );
};

export default SidebarItem;