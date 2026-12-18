import { NavLink, useNavigate } from "react-router-dom";
import { Building2, LogOut, X } from "lucide-react";
import type { LucideIcon } from "lucide-react";
import { useAuth } from "../../hooks/useAuth";

interface NavigationItem {
  label: string;
  path: string;
  icon: LucideIcon;
}

interface SidebarProps {
  title: string;
  navigation: NavigationItem[];
  isOpen?: boolean;
  onClose?: () => void;
}

export default function Sidebar({
  title,
  navigation,
  isOpen = false,
  onClose,
}: SidebarProps) {
  const { logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    onClose?.();
    logout();
    navigate("/login", { replace: true });
  };

  return (
    <>
      {/* Mobile Overlay */}
      {isOpen && (
        <button
          type="button"
          aria-label="Close navigation"
          onClick={onClose}
          className="fixed inset-0 z-40 bg-slate-950/50 backdrop-blur-sm lg:hidden"
        />
      )}

      {/* Sidebar */}
      <aside
        id="admin-sidebar"
        className={`
          fixed left-0 top-0 z-50
          flex h-dvh w-64 max-w-[85vw] flex-col
          bg-[#10213b] text-white
          transition-transform duration-300 ease-in-out
          lg:visible lg:translate-x-0
          ${
            isOpen
              ? "visible translate-x-0"
              : "invisible -translate-x-full"
          }
        `}
      >
        {/* Logo */}
        <div className="flex shrink-0 items-center gap-3 border-b border-slate-700 px-5 py-6">

          <div className="shrink-0 rounded-xl bg-blue-600 p-3">
            <Building2 size={25} />
          </div>

          <div className="min-w-0 flex-1">
            <h1 className="text-xl font-bold">
              SmartMall
            </h1>

            <p className="text-xs uppercase tracking-wider text-slate-400">
              {title}
            </p>
          </div>

          {/* Mobile Close Button */}
          <button
            type="button"
            onClick={onClose}
            aria-label="Close sidebar"
            className="rounded-lg p-2 text-slate-300 hover:bg-slate-700 lg:hidden"
          >
            <X size={21} />
          </button>

        </div>

        {/* Navigation */}
        <nav
          aria-label="Main navigation"
          className="flex-1 overflow-y-auto px-3 py-6"
        >
          <p className="mb-4 px-3 text-xs font-semibold tracking-widest text-slate-400">
            MAIN MENU
          </p>

          <div className="space-y-2">

            {navigation.map((item) => {
              const Icon = item.icon;

              return (
                <NavLink
                  key={item.path}
                  to={item.path}
                  end
                  onClick={onClose}
                  className={({ isActive }) =>
                    `flex items-center gap-3 rounded-lg px-4 py-3 text-sm font-medium transition-colors ${
                      isActive
                        ? "bg-blue-600 text-white shadow-md"
                        : "text-slate-300 hover:bg-slate-700 hover:text-white"
                    }`
                  }
                >
                  <Icon
                    size={20}
                    className="shrink-0"
                  />

                  <span>{item.label}</span>
                </NavLink>
              );
            })}

          </div>
        </nav>

        {/* Logout */}
        <div className="shrink-0 border-t border-slate-700 p-4">

          <button
            type="button"
            onClick={handleLogout}
            className="flex w-full items-center gap-3 rounded-lg px-4 py-3 text-red-300 transition hover:bg-red-500/10"
          >
            <LogOut size={20} />
            <span>Logout</span>
          </button>

        </div>

      </aside>
    </>
  );
}