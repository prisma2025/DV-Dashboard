import React, { useEffect, useState } from "react";
import { MapContainer, TileLayer, Marker, Popup, useMap } from "react-leaflet";
import L from "leaflet";
import NumOfZipCodes from "../../../types/Dashboard/NumOfZipCodes";
import { zipCodeCoordinates } from "../../../utils/zipCodesCoordinates";

interface MarkerData {
  position: [number, number];
  value: number;
  zipCode: string;
}

delete (L.Icon.Default.prototype as any)._getIconUrl;
L.Icon.Default.mergeOptions({
  iconRetinaUrl: "https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.7.1/images/marker-icon-2x.png",
  iconUrl: "https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.7.1/images/marker-icon.png",
  shadowUrl: "https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.7.1/images/marker-shadow.png",
});

interface MapWithMarkersProps {
  data: NumOfZipCodes;
}

const MapSizeHandler: React.FC = () => {
  const map = useMap();
  useEffect(() => {
    map.invalidateSize();
  }, [map]);
  return null;
};

const MapWithMarkers: React.FC<MapWithMarkersProps> = ({ data }) => {
  const [markers, setMarkers] = useState<MarkerData[]>([]);

  useEffect(() => {
    const processCoordinates = () => {
      const markerData: MarkerData[] = Object.entries(data)
        .map(([zipCode, value]) => {
          const coordinates = zipCodeCoordinates[zipCode];
          if (coordinates && coordinates.length === 2) {
            return {
              position: coordinates as [number, number],
              value,
              zipCode,
            };
          } else {
            return null;
          }
        })
        .filter((marker): marker is MarkerData => marker !== null);

      setMarkers(markerData);
    };

    processCoordinates();
  }, [data]);

  return (
    <div style={{ height: "100%", width: "100%", overflow: "hidden" }}>
      <MapContainer center={[51.1657, 10.4515]} zoom={6} scrollWheelZoom={true}>
        <MapSizeHandler />
        <TileLayer
          attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        />
        {markers.map((marker, index) => (
          <Marker key={index} position={marker.position}>
            <Popup>
              <strong>ZIP Code:</strong> {marker.zipCode}
              <br />
              <strong>Value:</strong> {marker.value}
            </Popup>
          </Marker>
        ))}
      </MapContainer>
    </div>
  );
};

export default MapWithMarkers;
