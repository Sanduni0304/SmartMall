

import { useEffect, useState } from "react";
import api from "./api/axios";
import { findShortestPath } from "./utils/pathfinding";

export default function App() {
  const [nodes, setNodes] = useState([]);
  const [edges, setEdges] = useState([]);
  const [status, setStatus] = useState("Loading map data...");
  const [route, setRoute] = useState([]);

  useEffect(() => {
    async function loadMapData() {
      try {
        const [nodesResponse, edgesResponse] = await Promise.all([
          api.get("/api/Map/nodes"),
          api.get("/api/Map/edges"),
        ]);

        setNodes(nodesResponse.data);
        setEdges(edgesResponse.data);

      const params = new URLSearchParams(window.location.search);

      const destinationId = Number(params.get("destNode"));

      if (
        !Number.isInteger(destinationId) ||
        destinationId <= 0
      ) {
        setRoute([]);
        setStatus("Please open a valid shop navigation link.");
        return;
      }

      const destination = nodesResponse.data.find(
        (node) => node.id === destinationId
      );

      if (!destination) {
        setRoute([]);
        setStatus("Destination not found.");
        return;
      }

      // For now, use the Main Entrance Kiosk as the starting point.
      const path = findShortestPath(
        nodesResponse.data,
        edgesResponse.data,
        18,
        destinationId
      );

      setRoute(path);

      if (path.length === 0) {
        setStatus("No route found to this destination.");
        return;
      }

        setStatus("Map data loaded successfully!");
      } catch (error) {
        setStatus(`Failed to load map data: ${error.message}`);
      }
    }

    loadMapData();
  }, []);

  return (
    <main style={{ padding: "24px", fontFamily: "Arial" }}>
      <h1>SmartMall Web App</h1>
      <p>{status}</p>



      <h2>Mall Map</h2>

<svg
  viewBox="0 0 800 600"
  aria-label="SmartMall map with locations"
  role="img"
  style={{
    display: "block",
    width: "100%",
    maxWidth: "800px",
    border: "1px solid #ccc",
  }}
>
  <image
    href="/mall_map.jpeg"
    x="0"
    y="0"
    width="800"
    height="600"
    preserveAspectRatio="none"
  />

<polyline
  points={route.map((node) => `${node.x},${node.y}`).join(" ")}
  fill="none"
  stroke="#0066ff"
  strokeWidth="5"
  strokeLinecap="round"
  strokeLinejoin="round"
/>

{route.length > 0 && (
  <>
    <circle
      cx={route[0].x}
      cy={route[0].y}
      r="8"
      fill="green"
      stroke="white"
      strokeWidth="2"
    />

    <circle
      cx={route[route.length - 1].x}
      cy={route[route.length - 1].y}
      r="8"
      fill="orange"
      stroke="white"
      strokeWidth="2"
    />
  </>
)}  

</svg>



{route.length > 0 && (
  <h2>Destination: {route[route.length - 1].name}</h2>
)}

<p>
  Route: Main Entrance Kiosk → {route[route.length - 1]?.name ?? "—"}
  <br />
  Green: Start | Orange: Destination | Blue: Route
</p>

{status === "Map data loaded successfully!" && route.length === 0 && (
  <p>No route found between these locations.</p>
)}

    </main>
  );
}
