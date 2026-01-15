import React from "react";
import { format } from 'date-fns'
import SkillsOrder from "../../../types/Orders/SkillsOrder";

interface ShowSkillOrderDetailsModalProps {
    closeModal: (e: React.MouseEvent<HTMLElement>) => void;
    extraObject: SkillsOrder;
}

const ShowStaffOrderDetailsModal: React.FC<ShowSkillOrderDetailsModalProps> = ({ extraObject, closeModal }: ShowSkillOrderDetailsModalProps) => {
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
                        <strong>Diözesanverband: </strong>
                        {extraObject.dioezesanverbandName}
                    </li>
                    <h3 className="font-bold">Skill 1:</h3>
                    <hr className="mb-2"/>
                    <li>
                        <strong>Angegebener Skill: </strong>
                        {extraObject.mySkillIs}
                    </li>
                    <li>
                        <strong>Zeitslot: </strong>
                        {extraObject.skillTimeslot}
                    </li>
                    <li>
                        <strong>Wunsch-Ort: </strong>
                        {extraObject.skillPlace}
                    </li>
                    <h3 className="font-bold">Skill 2:</h3>
                    <hr className="mb-2"/>
                    <li>
                        <strong>Angegebener Skill: </strong>
                        {extraObject.mySecondSkillIs}
                    </li>
                    <li>
                        <strong>Zeitslot: </strong>
                        {extraObject.skillSecondTimeslot}
                    </li>
                    <li>
                        <strong>Wunsch-Ort: </strong>
                        {extraObject.skillSecondPlace}
                    </li>
                    <h3 className="font-bold">Kontakt für Skill:</h3>
                    <hr className="mb-2"/>
                    <li>
                        <strong>Kontakt: </strong>
                        {extraObject.skillContact}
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
