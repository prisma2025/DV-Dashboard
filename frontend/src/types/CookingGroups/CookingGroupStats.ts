import PresenceDayStats from "./PresenceDayStats";

export default interface CookingGroupStat {
    numOfDvParticipants: number;
    numOfBarHelpers: number;
    numOfProjectTeamAndHelpers:number;
    numParticipantsAndHelpersTotal: number;
    presenceDayStats: Record<string, PresenceDayStats>;
};