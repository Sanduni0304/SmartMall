import { useAuth } from "../../hooks/useAuth";
import { ChevronDown, Menu } from "lucide-react";
import { Link } from "react-router-dom";

interface HeaderProps {
  title: string;
  profilePath: string;
  onMenuClick?: () => void;
  isMenuOpen?: boolean;
}

export default function Header({
  title,
  profilePath,
  onMenuClick,
  isMenuOpen = false,
}: HeaderProps) {
  const { user } = useAuth();

  const initials = user?.fullName
    ?.split(" ")
    .filter(Boolean)
    .map((name) => name.charAt(0))
    .slice(0, 2)
    .join("")
    .toUpperCase();

  return (
    <header className="sticky top-0 z-30 flex h-16 items-center justify-between gap-3 border-b border-slate-200 bg-white px-3 sm:px-6 lg:h-20 lg:px-8">

      {/* Left Section */}
      <div className="flex min-w-0 items-center gap-3">

        {/* Mobile Menu Button */}
        <button
          type="button"
          onClick={onMenuClick}
          aria-label="Open navigation menu"
          aria-expanded={isMenuOpen}
          aria-controls="admin-sidebar"
          className="shrink-0 rounded-lg p-2 text-slate-700 transition hover:bg-slate-100 lg:hidden"
        >
          <Menu size={24} />
        </button>

        {/* Page Title */}
        <div className="min-w-0">

          <h2 className="truncate text-base font-semibold text-slate-800 sm:text-lg lg:text-xl">
            {title}
          </h2>

          <p className="hidden text-sm text-slate-500 sm:block">
            SmartMall Administration
          </p>

        </div>

      </div>

      {/* User Profile */}
      <Link
        to={profilePath}
        aria-label="My profile"
        className="flex shrink-0 items-center gap-3 rounded-lg p-1 transition hover:bg-slate-50 sm:p-2"
      >

        <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-blue-100 text-sm font-bold text-blue-700 sm:h-11 sm:w-11">
          {initials || "U"}
        </div>

        <div className="hidden max-w-40 sm:block">

          <p className="truncate text-sm font-semibold text-slate-800">
            {user?.fullName || "User"}
          </p>

          <p className="text-xs text-slate-500">
            {user?.role}
          </p>

        </div>

        <ChevronDown
          size={16}
          className="hidden text-slate-400 sm:block"
        />

      </Link>

    </header>
  );
}