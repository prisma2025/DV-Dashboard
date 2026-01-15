import { LatLngTuple } from "leaflet";

export default interface ZipCoordinates {
    [zipCode: string]: LatLngTuple;
  }