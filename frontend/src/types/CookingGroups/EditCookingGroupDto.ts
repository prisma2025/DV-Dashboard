export default interface EditCookingGroupDto{
    id:string,
    name:string,
    description: string,
    dioezesanverbandIds: number[],
    barIds: number[]|null,
    includeProjektTeamAndHelpers:boolean
}