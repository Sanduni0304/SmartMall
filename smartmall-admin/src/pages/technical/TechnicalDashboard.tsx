
// Import authentication hook to get logged-in user details and logout function
import { useAuth } from "../../hooks/useAuth";

// Import role labels to display the user's role
import { ROLE_LABELS } from "../../constants/roles";

// Import icons used in the dashboard UI
import {
  LayoutDashboard,
  Layers,
  Map,
  MapPin,
  Route,
  Bluetooth,
  CarFront,
  UserCircle,
  LogOut,
  Bell,
  Building2,
  Activity,
} from "lucide-react";


// Define sidebar menu items for the Technical Officer
const menuItems = [
  { label: "Dashboard", icon: LayoutDashboard, active: true },
  { label: "Floor Management", icon: Layers },
  { label: "Floor Maps", icon: Map },
  { label: "Map Nodes", icon: MapPin },
  { label: "Map Edges", icon: Route },
  { label: "BLE Beacons", icon: Bluetooth },
  { label: "Parking Zones", icon: Building2 },
  { label: "Parking Slots", icon: CarFront },
];


// Define the summary cards displayed on the dashboard
const summaryCards = [
  { title: "Total Floors", icon: Layers },
  { title: "Map Nodes", icon: MapPin },
  { title: "Map Edges", icon: Route },
  { title: "BLE Beacons", icon: Bluetooth },
  { title: "Parking Zones", icon: Building2 },
  { title: "Parking Slots", icon: CarFront },
];


// Main Technical Officer Dashboard component
export default function TechnicalDashboard() {

  // Get the logged-in user details and logout function
  const { user, logout } = useAuth();

  // If no authenticated user exists, don't display the dashboard
  if (!user) return null;

  return (
    <div className="min-h-screen flex bg-slate-100">

      {/* =====================================
          SIDEBAR - Technical Officer Navigation
          ===================================== */}

      <aside className="w-64 bg-[#142744] text-white
        flex flex-col min-h-screen">

        {/* Application name and portal title */}
        <div className="p-5 border-b border-slate-700">
          <h1 className="text-xl font-bold">
            SmartMall
          </h1>
          <p className="text-xs text-slate-400">
            TECHNICAL PORTAL
          </p>
        </div>

        {/* Sidebar navigation menu */}
        <div className="p-4 flex-1">

          <p className="text-xs text-slate-400 mb-4">
            MAIN MENU
          </p>

          <nav className="space-y-2">

            {/* Display each sidebar menu item */}
            {menuItems.map((item) => {
              const Icon = item.icon;

              return (
                <button
                  key={item.label}
                  disabled={!item.active}
                  className={`w-full flex items-center gap-3
                    px-3 py-3 rounded-lg text-sm text-left
                    ${item.active
                      ? "bg-blue-600 text-white"
                      : "text-slate-300 opacity-70 cursor-not-allowed"
                    }`}
                >
                  {/* Display the relevant menu icon */}
                  <Icon size={19} />

                  {item.label}
                </button>
              );
            })}
          </nav>
        </div>

        {/* Logout button at the bottom of the sidebar */}
        <div className="p-4 border-t border-slate-700">
          <button
            onClick={logout}
            className="flex items-center gap-3
              text-red-300 hover:text-red-200"
          >
            <LogOut size={19} />
            Logout
          </button>
        </div>
      </aside>


      {/* =====================================
          MAIN CONTENT - Dashboard Area
          ===================================== */}

      <main className="flex-1 min-w-0">

        {/* Top header containing page title and user information */}
        <header className="h-16 bg-white border-b
          flex items-center justify-between px-6">

          {/* Current page information */}
          <div>
            <h2 className="font-semibold text-slate-800">
              Dashboard
            </h2>

            <p className="text-xs text-slate-500">
              SmartMall Technical Administration
            </p>
          </div>

          {/* Logged-in user's information */}
          <div className="flex items-center gap-4">

            {/* Notification icon */}
            <Bell size={20} className="text-slate-500" />

            {/* User profile details */}
            <div className="flex items-center gap-2">
              <UserCircle size={30}
                className="text-blue-600" />

              <div>
                <p className="text-sm font-semibold">
                  {user.fullName}
                </p>

                {/* Display the user's role */}
                <p className="text-xs text-slate-500">
                  {ROLE_LABELS[user.role]}
                </p>
              </div>
            </div>
          </div>
        </header>


        {/* Dashboard page content */}
        <div className="p-6">

          {/* =====================================
              WELCOME SECTION
              ===================================== */}

          <section className="bg-gradient-to-r
            from-[#142744] to-blue-700
            text-white rounded-xl p-7 mb-6">

            <p className="text-sm text-blue-100">
              SMARTMALL TECHNICAL MANAGEMENT
            </p>

            {/* Display a personalized welcome message */}
            <h1 className="text-2xl font-bold mt-2">
              Welcome, {user.fullName}!
            </h1>

            <p className="text-sm text-blue-100 mt-2">
              Manage indoor navigation and parking
              configurations from one place.
            </p>
          </section>


          {/* =====================================
              TECHNICAL SUMMARY CARDS
              ===================================== */}

          <div className="flex items-center justify-between mb-4">

            <h2 className="font-bold text-lg">
              Technical Overview
            </h2>

            {/* Indicates that live API integration is not completed */}
            <span className="text-xs text-slate-500">
              Live data integration pending
            </span>
          </div>

          {/* Display technical information summary cards */}
          <div className="grid grid-cols-1 sm:grid-cols-2
            xl:grid-cols-3 gap-4">

            {summaryCards.map((card) => {
              const Icon = card.icon;

              return (
                <div
                  key={card.title}
                  className="bg-white rounded-xl p-5
                    border border-slate-200 shadow-sm"
                >

                  {/* Card title and icon */}
                  <div className="flex justify-between
                    items-center">

                    <p className="text-sm text-slate-500">
                      {card.title}
                    </p>

                    <div className="bg-blue-50 p-3 rounded-lg">
                      <Icon size={21}
                        className="text-blue-600" />
                    </div>
                  </div>

                  {/* Placeholder for actual database count */}
                  <h3 className="text-2xl font-bold mt-3">
                    --
                  </h3>

                </div>
              );
            })}
          </div>


          {/* =====================================
              SYSTEM OVERVIEW AND QUICK ACTIONS
              ===================================== */}

          <div className="grid grid-cols-1
            xl:grid-cols-3 gap-5 mt-6">

            {/* System overview section */}
            <section className="xl:col-span-2
              bg-white rounded-xl p-5
              border border-slate-200">

              <h2 className="font-bold mb-4">
                System Overview
              </h2>

              {/* Placeholder for future technical status information */}
              <div className="flex items-center gap-3
                bg-slate-50 rounded-lg p-4">

                <Activity className="text-blue-600" />

                <div>
                  <p className="font-medium text-sm">
                    Technical Configuration
                  </p>

                  <p className="text-xs text-slate-500">
                    Connect your technical modules
                    to monitor SmartMall data.
                  </p>
                </div>
              </div>
            </section>


            {/* Quick actions section */}
            <section className="bg-white rounded-xl
              p-5 border border-slate-200">

              <h2 className="font-bold mb-4">
                Quick Actions
              </h2>

              {/* Display shortcuts to important technical modules */}
              {[
                "Manage Floors",
                "Manage Floor Maps",
                "Manage Navigation Nodes",
                "Manage Parking",
              ].map((action) => (

                <div
                  key={action}
                  className="border rounded-lg p-3 mb-3
                    text-sm text-slate-600"
                >
                  {action}
                </div>

              ))}
            </section>

          </div>
        </div>
      </main>
    </div>
  );
}
