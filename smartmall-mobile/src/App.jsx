import { useEffect, useState } from "react";
import api from "./api/axios";
import FindYourCar from "./FindYourCar";
import "./ShopNavigation.css";
import Chatbot from "./Chatbot";

// Floor IDs and canvas sizes match the new kiosk configuration.
const FLOOR_MAPS = {
  1: {
    name: "Ground floor",
    image: "/maps/FLOOR_DEMARCATE_-_GROUND_FLOOR.svg",
    width: 1058,
    height: 1346,
  },

  2: {
    name: "Level 1",
    image: "/maps/FLOOR_DEMARCATE_-_FIRST_FLOOR.svg",
    width: 1047,
    height: 1390,
  },
};

// Keep route order, including routes that return to an earlier floor.
function splitRouteByFloor(path) {
  const segments = [];

  for (const node of path) {
    const previousSegment = segments[segments.length - 1];

    if (
      !previousSegment ||
      previousSegment.floorId !== node.floorId
    ) {
      segments.push({
        floorId: node.floorId,
        nodes: [node],
      });
    } else {
      previousSegment.nodes.push(node);
    }
  }

  return segments;
}

export default function App() {

    // Read query parameters from the current URL.
    const params = new URLSearchParams(window.location.search);

    // Open the parking information page.
    if (params.get("mode") === "find-car") {
        return <FindYourCar />;
    }

    // Open the AI chatbot page.
    if (params.get("mode") === "chatbot") {
        return <Chatbot />;
    }

    // Otherwise, display the existing navigation page.
    return <ShopNavigation />;
}

function ShopNavigation() {
  const [status, setStatus] = useState("Loading navigation...");
  const [route, setRoute] = useState([]);
  const [segmentIndex, setSegmentIndex] = useState(0);

  useEffect(() => {
    const controller = new AbortController();

    async function loadRoute() {
      const params = new URLSearchParams(window.location.search);

      const startNodeId = Number(params.get("startNode"));
      const destinationId = Number(params.get("destNode"));

      if (
        !Number.isInteger(startNodeId) ||
        startNodeId <= 0 ||
        !Number.isInteger(destinationId) ||
        destinationId <= 0
      ) {
        setStatus(
          "Invalid navigation link. Please scan the kiosk QR code again."
        );

        return;
      }

      try {
        if (!import.meta.env.VITE_API_BASE_URL) {
          throw new Error(
            "API URL is missing. Set VITE_API_BASE_URL and restart Vite."
          );
        }

        const response = await api.get("/Map/route", {
          params: {
            startId: startNodeId,
            destNode: destinationId,
          },
          signal: controller.signal,
        });

        const path = response.data;

        if (!Array.isArray(path) || path.length === 0) {
          throw new Error("No route found.");
        }

        // Check that every route point can be displayed.
        for (const node of path) {
          if (!FLOOR_MAPS[node.floorId]) {
            throw new Error(
              `No map is configured for floor ${node.floorId}.`
            );
          }

          if (
            !Number.isFinite(node.x) ||
            !Number.isFinite(node.y)
          ) {
            throw new Error(
              "The route contains invalid map coordinates."
            );
          }
        }

        setRoute(path);
        setSegmentIndex(0);
        setStatus("Navigation route loaded successfully!");
      } catch (error) {
        // Ignore an unfinished request when the component is removed.
        if (controller.signal.aborted) return;

        const body = error.response?.data;

        const message =
          typeof body === "string"
            ? body
            : body?.message || error.message;

        setRoute([]);
        setStatus(`Failed to load route: ${message}`);
      }
    }

    loadRoute();

    return () => controller.abort();
  }, []);

  const segments = splitRouteByFloor(route);
  const segment = segments[segmentIndex];

  const floor = segment
    ? FLOOR_MAPS[segment.floorId]
    : null;

  const isFirstSegment = segmentIndex === 0;
  const isLastSegment = segmentIndex === segments.length - 1;

  const nextSegment = segments[segmentIndex + 1];
  const destination = route[route.length - 1];

  const start = segment?.nodes[0];
  const end = segment?.nodes[segment.nodes.length - 1];

  return (
    <main className="navigation-page">
      <h1>SmartMall Navigation</h1>

      <p className="navigation-status" role="status">
        {status}
      </p>

      {segment && floor && (
        <>
          <h2>Route to {destination.name}</h2>

          <p className="navigation-step">
            Step {segmentIndex + 1} of {segments.length}
            {" — "}
            {floor.name}
          </p>

          <svg
            className="navigation-map"
            viewBox={`0 0 ${floor.width} ${floor.height}`}
            role="img"
            aria-label={`Navigation route on ${floor.name}`}
          >
            {/* Fit the floor SVG inside the kiosk canvas size. */}
            <image
              href={floor.image}
              x="0"
              y="0"
              width={floor.width}
              height={floor.height}
              preserveAspectRatio="xMidYMid meet"
            />

            {/* Draw an animated dashed route on the current floor. */}
            {segment.nodes.length > 1 && (
              <polyline
                points={segment.nodes
                  .map((node) => `${node.x},${node.y}`)
                  .join(" ")}
                fill="none"
                stroke="#0066ff"
                strokeWidth="6"
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeDasharray="12 12"
              >
                <animate
                  attributeName="stroke-dashoffset"
                  from="48"
                  to="0"
                  dur="2s"
                  repeatCount="indefinite"
                />
              </polyline>
            )}

            {/* Kiosk or arrival point on the current floor. */}
            <circle
              cx={start.x}
              cy={start.y}
              r="10"
              fill={isFirstSegment ? "green" : "#0066ff"}
              stroke="white"
              strokeWidth="3"
            />

            {/* Destination or connection to the next floor. */}
            <circle
              cx={end.x}
              cy={end.y}
              r="12"
              fill={isLastSegment ? "orange" : "#7c3aed"}
              stroke="white"
              strokeWidth="3"
            />
          </svg>

          <p className="navigation-instruction">
            {isLastSegment
              ? `Destination on this floor: ${destination.name}`
              : `Follow the route to the floor connection, then continue to ${
                  FLOOR_MAPS[nextSegment.floorId].name
                }.`}
          </p>

          {route.length === 1 && (
            <p>You are already at the destination.</p>
          )}

          <div className="navigation-controls">
            <button
              type="button"
              disabled={isFirstSegment}
              onClick={() => setSegmentIndex(segmentIndex - 1)}
            >
              Previous step
            </button>

            <button
              type="button"
              disabled={isLastSegment}
              onClick={() => setSegmentIndex(segmentIndex + 1)}
            >
              Next step
            </button>
          </div>

          <p className="navigation-legend">
            Green — kiosk · Blue — route or floor arrival ·
            Purple — floor connection · Orange — destination
          </p>
        </>
      )}
    </main>
  );
}