
import { useEffect, useState } from "react";
import api from "./api/axios";
import FindYourCar from "./FindYourCar"; 

export default function App() {
  const params = new URLSearchParams(window.location.search);

  // The parking QR link uses ?mode=find-car to open the parking form.
  if (params.get("mode") === "find-car") {
    return <FindYourCar />;
  }

  return <ShopNavigation />;
}

function ShopNavigation() {
  const [status, setStatus] = useState("Loading navigation...");
  const [route, setRoute] = useState([]);
  const [shopName, setShopName] = useState("");

  useEffect(() => {
    async function loadRoute() {
      const params = new URLSearchParams(window.location.search);

      const startNodeId = Number(params.get("startNode"));
      const destinationId = Number(params.get("destNode"));
      const selectedShop = params.get("shop") || "";

      setShopName(selectedShop);

      if (
        !Number.isInteger(startNodeId) ||
        startNodeId <= 0 ||
        !Number.isInteger(destinationId) ||
        destinationId <= 0
      ) {
        setStatus("Invalid navigation link. Please scan the kiosk QR code again.");
        return;
      }

      try {
        setStatus("Loading navigation route...");

        const response = await api.get("/Map/route", {
          params: {
            startId: startNodeId,
            destNode: destinationId,
          },
        });

        if (!Array.isArray(response.data) || response.data.length === 0) {
          setRoute([]);
          setStatus("No route found.");
          return;
        }

        setRoute(response.data);
        setStatus("Navigation route loaded successfully!");
      } catch (error) {
        console.error("Route loading error:", error);

        setStatus(
          `Failed to load route: ${
            error.response?.data?.message ||
            error.message
          }`
        );
      }
    }

    loadRoute();
  }, []);

  return (
    <main
      style={{
        padding: "20px",
        fontFamily: "Arial, sans-serif",
        maxWidth: "900px",
        margin: "0 auto",
      }}
    >
      <h1>SmartMall Navigation</h1>

      <p>{status}</p>

      <h2>{shopName ? `Route to ${shopName}` : "Mall Map"}</h2>

      <svg
        viewBox="0 0 800 600"
        role="img"
        aria-label="Mall navigation map"
        style={{
          display: "block",
          width: "100%",
          height: "auto",
          border: "1px solid #ccc",
          borderRadius: "8px",
        }}
      >
        {/* Same mall map used by the Kiosk */}
        <image
          href="/mall_map.jpeg"
          x="0"
          y="0"
          width="800"
          height="600"
          preserveAspectRatio="none"
        />

        {/* Navigation route */}
        {route.length > 1 && (
          <polyline
            points={route
              .map((node) => `${node.x},${node.y}`)
              .join(" ")}
            fill="none"
            stroke="#0066ff"
            strokeWidth="6"
            strokeLinecap="round"
            strokeLinejoin="round"
          />
        )}

        {/* Kiosk starting point */}
        {route.length > 0 && (
          <circle
            cx={route[0].x}
            cy={route[0].y}
            r="10"
            fill="green"
            stroke="white"
            strokeWidth="3"
          />
        )}

        {/* Destination point */}
        {route.length > 0 && (
          <circle
            cx={route[route.length - 1].x}
            cy={route[route.length - 1].y}
            r="12"
            fill="orange"
            stroke="white"
            strokeWidth="3"
          />
        )}
      </svg>

      {route.length > 0 && (
        <>
          <h3>
            Destination: {route[route.length - 1].name}
          </h3>

          <p>
            Start: {route[0].name}
            <br />
            Destination: {route[route.length - 1].name}
            <br />
            Total route points: {route.length}
          </p>

          <p>
            <span style={{ color: "green" }}>●</span> Kiosk
            {"  "}
            <span style={{ color: "orange" }}>●</span> Destination
            {"  "}
            <span style={{ color: "#0066ff" }}>━</span> Route
          </p>
        </>
      )}
    </main>
  );
}
