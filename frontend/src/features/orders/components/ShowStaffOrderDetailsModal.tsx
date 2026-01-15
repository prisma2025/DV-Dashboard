import React from "react";
import { format } from 'date-fns'
import StaffOrder from "../../../types/Orders/StaffOrder";
import { faSquareCheck, faRectangleXmark } from "@fortawesome/free-regular-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";

interface ShowStaffOrderDetailsModalProps {
    closeModal: (e: React.MouseEvent<HTMLElement>) => void;
    extraObject: StaffOrder;
}

const ShowStaffOrderDetailsModal: React.FC<ShowStaffOrderDetailsModalProps> = ({ extraObject, closeModal }: ShowStaffOrderDetailsModalProps) => {
    const getItemNameForId = (itemId:number) => {
        switch(itemId){
            case 1:
                return "Teilnehmer*in";
            case 23:
                return "Diözesanhelfer*in";
            case 5:
                return "Projekthelfer*in";
            case 20:
                return "Bar-/Café-Helfer*in";
            case 45:
                return "Projekt-Team";
            case 46:
                return "Auf- und Abbau-Helfer*in";
            case 21:
                return "Gast (m. Übernachtung)";
            case 22:
                return "Gast (o. Übernachtung)";
            case 44:
                return "Kind";
            default:
                return "Sonstige";
        }
    }

    return (
        <>
            <div className="p-4">
                <ul className="mt-4">
                    <h3 className="font-bold">Anmeldedaten</h3>
                    <hr className="mb-2"/>
                    <li>
                        <strong>Anmeldecode: </strong>
                        {extraObject.code}
                    </li>
                    <li>
                        <strong>Anwesend: </strong>
                        {extraObject.isCheckedIn 
                            ? <FontAwesomeIcon icon={faSquareCheck} size='xl' className="text-success ml-3" /> 
                            : <FontAwesomeIcon icon={faRectangleXmark} size='xl' className="text-error ml-3" /> 
                        }                    
                    </li>
                    <li>
                        <strong>Anmeldedatum: </strong>
                        {format(extraObject.orderDate, 'dd.MM.yyyy HH:mm')} Uhr
                    </li>
                    <li>
                        <strong>Produkt: </strong>
                        {getItemNameForId(extraObject.item)}
                    </li>
                    <li>
                        <strong>Anreisedatum: </strong>
                        {format(extraObject.dateOfArrival, 'dd.MM.yyyy') === "01.01.0001" ? "" : format(extraObject.dateOfArrival, 'dd.MM.yyyy')}
                    </li>
                    <li>
                        <strong>Abreisedatum: </strong>
                        {format(extraObject.dateOfDeparture, 'dd.MM.yyyy') === "01.01.0001" ? "" : format(extraObject.dateOfDeparture, 'dd.MM.yyyy')}
                    </li>
                    <li>
                        <strong>Erstes Essen am Platz: </strong>
                        {extraObject.firstMealOnSite}
                    </li>
                    <li>
                        <strong>Letzes Essen am Platz: </strong>
                        {extraObject.lastMealOnSite}
                    </li>
                    <li>
                        <strong>Art d. Anreise: </strong>
                        {extraObject.transportationMethod}
                    </li>
                    <h3 className="mt-2 font-bold">Persönliche Daten</h3>
                    <hr className="mb-2"/>
                    <li>
                        <strong>E-Mail: </strong>
                        {extraObject.email}
                    </li>
                    <li>
                        <strong>Name: </strong>
                        {extraObject.name}
                    </li>
                    <li>
                        <strong>Geburtsdatum: </strong>
                        {extraObject.dateOfBirth === "" ? extraObject.dateOfBirth : format(extraObject.dateOfBirth, 'dd.MM.yyyy')}
                    </li>
                    <h3 className="mt-2 font-bold">DPSG-Mitgliedschaft</h3>
                    <hr className="mb-2"/>
                    <li>
                        <strong>Nami-Nummer: </strong>
                        {extraObject.membershipNumber}
                    </li>
                    <li>
                        <strong>Diözesanverband: </strong>
                        {extraObject.dioezesanverbandName}
                    </li>
                    <li>
                        <strong>Gruppierung: </strong>
                        {extraObject.group === "" ? extraObject.groupOther:extraObject.group}
                    </li>
                    <h3 className="mt-2 font-bold">Ernährung</h3>
                    <hr className="mb-2"/>
                    <li>
                        <strong>Ernährungs-Art: </strong>
                        {extraObject.foodType}
                    </li>
                    {
                        extraObject.hasAllergiesOrDietaryRules &&
                        <>           
                            <li>
                                <strong>Ernährungsgebot: </strong>
                                {extraObject.dietaryRule}
                            </li>           
                            <li>
                                <strong>Allergien: </strong>
                                {extraObject.allergies.join(", ")}
                            </li>
                            <li>
                                <strong>sonst. Allergien: </strong>
                                {extraObject.allergiesOthers}
                            </li>
                        </>
                    }
                    <h3 className="mt-2 font-bold">Helfenden-Angaben</h3>
                    <hr className="mb-2"/>
                    <li>
                        <strong>Arbeitsgruppe (Team): </strong>
                        {extraObject.workingGroup}
                    </li>
                    <li>
                        <strong>Feste Aufgabe: </strong>
                        {extraObject.assignedTask}
                    </li>
                    <li>
                        <strong>Bar/Café: </strong>
                        {extraObject.barName}
                    </li>
                    <li>
                        <strong>Andere feste Aufgabe/Rolle: </strong>
                        {extraObject.assignedTaskOther}
                    </li>
                    <li>
                        <strong>Hat Sanitäts- oder Rettungsdienstliche Kenntnisse: </strong>
                        {extraObject.medicalSkills ? "Ja" : "Nein"}
                    </li>
                    <li>
                        <strong>Darf Radlader fahren: </strong>
                        {extraObject.canDriveLoader ? "Ja" : "Nein"}
                    </li>
                    <li>
                        <strong>Darf Gabelstapler fahren: </strong>
                        {extraObject.canDriveForklift ? "Ja" : "Nein"}
                    </li>
                    <li>
                        <strong>Kann kleine Gruppen gut führen: </strong>
                        {extraObject.canLeadGroups ? "Ja" : "Nein"}
                    </li>
                    <li>
                        <strong>Weitere Skills & Berechtigungen: </strong>
                        {extraObject.skillsOther}
                    </li>
                    <h3 className="mt-2 font-bold">Sonstiges</h3>
                    <hr className="mb-2"/>
                    <li>
                        <strong>Sonstiges: </strong>
                        {extraObject.comments}
                    </li>
                </ul>
            </div>
            <div className="modal-action">
                <button className="btn btn-ghost" onClick={closeModal}>Cancel</button>
            </div>
        </>
    );
};

export default ShowStaffOrderDetailsModal;
