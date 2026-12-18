import { useEffect, useState } from "react";
import { Outlet, useLocation } from "react-router-dom";

import Sidebar from "../components/common/Sidebar";
import Header from "../components/common/Header";

import { managerNavigation } from "../constants/managerNavigation";

export default function ManagerLayout() {
  const location = useLocation();

  const [isSidebarOpen, setIsSidebarOpen] =
    useState(false);

  const currentPage = managerNavigation.find(
    (item) => item.path === location.pathname
  );

  const closeSidebar = () => {
    setIsSidebarOpen(false);
  };

  // Close sidebar when Escape is pressed
  useEffect(() => {
    if (!isSidebarOpen) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setIsSidebarOpen(false);
      }
    };

    window.addEventListener(
      "keydown",
      handleKeyDown
    );

    return () => {
      window.removeEventListener(
        "keydown",
        handleKeyDown
      );
    };
  }, [isSidebarOpen]);

  // Prevent background scrolling while
  // mobile sidebar is open
  useEffect(() => {
    if (!isSidebarOpen) return;

    const desktopQuery = window.matchMedia(
      "(min-width: 1024px)"
    );

    if (desktopQuery.matches) return;

    const previousOverflow =
      document.body.style.overflow;

    document.body.style.overflow = "hidden";

    const handleResize = () => {
      if (desktopQuery.matches) {
        setIsSidebarOpen(false);
      }
    };

    desktopQuery.addEventListener(
      "change",
      handleResize
    );

    return () => {
      document.body.style.overflow =
        previousOverflow;

      desktopQuery.removeEventListener(
        "change",
        handleResize
      );
    };
  }, [isSidebarOpen]);

  return (
    <div className="min-h-dvh bg-slate-100">

      <Sidebar
        title="Manager Portal"
        navigation={managerNavigation}
        isOpen={isSidebarOpen}
        onClose={closeSidebar}
      />

      {/* Main Layout */}
      <div className="min-h-dvh min-w-0 lg:ml-64">

        <Header
          title={currentPage?.label || "Manager Panel"}
          profilePath="/manager/profile"
          onMenuClick={() =>
            setIsSidebarOpen((previous) => !previous)
          }
          isMenuOpen={isSidebarOpen}
        />

        {/* Page Content */}
        <main className="min-w-0 p-3 sm:p-5 md:p-6 xl:p-8">

          <Outlet />

        </main>

      </div>

    </div>
  );
}