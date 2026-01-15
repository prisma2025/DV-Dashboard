import Diozese from "../Dioezesanverband/Diozese";

export default interface CookingGroup{
    id:string,
    name:string,
    description:string,
    dioezesanverbands:Diozese[],
    barIds:number[]|null,
    includeProjektTeamAndHelpers:boolean
}