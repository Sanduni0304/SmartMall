import { useState } from "react";
import api from "./api/axios";
import "./FindYourCar.css";

export default function FindYourCar() {
  const [licensePlate, setLicensePlate] = useState("");
  const [parkingDetails, setParkingDetails] = useState(null);
  const [error, setError] = useState("");
  const [isSearching, setIsSearching] = useState(false);

  async function handleSubmit(event) {
    // Keep the browser on this page when the form is submitted.
    event.preventDefault();

    // Clear the previous result and remove spaces around the plate.
    setError("");
    setParkingDetails(null);
    const plate = licensePlate.trim();

    if (!plate) {
      setError("Please enter your vehicle number plate.");
      return;
    }

    setIsSearching(true);

    try {
      // Encode the plate so it can be used safely in the URL path.
      const response = await api.get(
        `/Parking/find-car/${encodeURIComponent(plate)}`
      );

      setParkingDetails(response.data);
    } catch (requestError) {
      if (requestError.response?.status === 404) {
        setError(
          requestError.response.data?.message ||
            "No parking details found for this vehicle."
        );
      } else {
        setError("Could not look up your vehicle. Please try again.");
      }
    } finally {
      // Enable the form again whether the search succeeded or failed.
      setIsSearching(false);
    }
  }

  return (
    <main className="find-car-page">
      <section className="find-car-card">
        <h1>Find Your Car</h1>
        <p>Find where you parked at SmartMall</p>

        <form onSubmit={handleSubmit}>
          <label htmlFor="vehicle-plate">Vehicle Number Plate</label>
          <input
            id="vehicle-plate"
            name="licensePlate"
            type="text"
            placeholder="ABC-1234"
            autoCapitalize="characters"
            autoComplete="off"
            spellCheck={false}
            value={licensePlate}
            onChange={(event) => setLicensePlate(event.target.value)}
            disabled={isSearching}
          />

          <button type="submit" disabled={isSearching}>
            {isSearching ? "Searching..." : "Find My Car"}
          </button>
        </form>

        {error && <p role="alert">{error}</p>}

        {parkingDetails && (
          <section aria-live="polite">
            <h2>Your Car Location</h2>
            <dl>
              <dt>Parking Zone</dt>
              <dd>{parkingDetails.zoneName}</dd>

              <dt>Parking Slot</dt>
              <dd>{parkingDetails.slotNumber}</dd>

              <dt>Entry Time</dt>
              <dd>{new Date(parkingDetails.entryTime).toLocaleString()}</dd>
            </dl>
          </section>
        )}
      </section>
    </main>
  );
}