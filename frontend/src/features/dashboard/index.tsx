import DashboardStats from './components/DashboardStats'
import NumOfAllergiesList from './components/NumOfAllergiesList'
import OrdersByDayChart from './components/OrdersByDayChart'
import NumOfGroupsBarChart from './components/NumOfGroupsBarChart'
import FoodTypeDoughnutChart from './components/FoodTypeDoughnutChart'
import { useEffect, useState } from 'react'
import OrdersStats from '../../types/Dashboard/OrdersStats'
import axios, { AxiosError, AxiosResponse } from 'axios'
import { hasAnyRole } from '../../app/checkRoles'
import CookingGroupSelector from '../../components/misc/CookingGroupSelector'
import { useSearchParams } from 'react-router-dom'
import { USER_ROLES } from '../../app/roles'
import { isInRequiredRole } from '../../app/checkRoles';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'
import { faBaby, faBriefcase, faCampground, faCircleInfo, faDrumstickBite, faLeaf, faMartiniGlassCitrus, faPeopleGroup, faPersonChalkboard, faPersonDigging, faSeedling, faUserGroup, faUsers } from '@fortawesome/free-solid-svg-icons'
import CheckinStatusByItemsBarChart from './components/CheckinStatusByItemsBarChart'
import CheckinStatusPieChart from './components/CheckinStatusPieChart'

const INITIAL_ORDERS_STATS_OBJ:OrdersStats = {
    groupName: "",
    ordersHelpers: 0,
    ordersLastTwoWeeks: 0,
    ordersParticipants: 0,
    ordersChildren: 0,
    ordersTotal: 0,
    ordersByDay: {},
    numOfAllergies: {},
    numOfFoodType: {},
    numOfGroups: {},
    allergiesAndDietaryRulesTotal: 0,
    numOfZipCodes: {},
    numOfDietaryRules: {},
    helpersBar: 0,
    helpersDv: 0,
    helpersProject: 0,
    helpersTeam: 0,
    helpersConstructionDismantling: 0,
    guests: 0,
    ordersTotalCheckedIn: 0,
    ordersParticipantsCheckedIn: 0,
    ordersHelpersCheckedIn: 0,
    ordersChildrenCheckedIn: 0,
    helpersDvCheckedIn: 0,
    helpersProjectCheckedIn: 0,
    helpersBarCheckedIn: 0,
    helpersTeamCheckedIn: 0,
    helpersConstructionDismantlingCheckedIn: 0,
    guestsCheckedIn: 0
}

const Dashboard: React.FC = () => {
    const [ordersStats, setOrdersStats] = useState<OrdersStats>(INITIAL_ORDERS_STATS_OBJ);
    const [searchParams] = useSearchParams();
    const cookingGroupId = searchParams.get("cookingGroup") ?? "";

    useEffect(() => {
        axios.get(`/Stats/Orders?cookingGroupId=${cookingGroupId}`)
            .then((res:AxiosResponse<OrdersStats>) => {
                setOrdersStats(res.data);
            })
            .catch((err:AxiosError) => {
                console.error(err.message);
            })
    },[cookingGroupId]);

    return(
        <>
            {hasAnyRole() ?
            <>
                <div className="flex items-center bg-blue-500 text-white text-sm font-bold px-4 py-3 mb-10" role="alert">
                    <div className='flex justify-center'>
                        <FontAwesomeIcon icon={faCircleInfo} size='lg' className='w-8 h-8 mr-3' />
                        <div>
                            <p>Aus technischen Gründen werden die Daten für das DV-Dashboard nur einmal stündlich aktualisiert. Die hier angezeigten Werte können daher von den tatsächlichen Anmeldezahlen leicht abweichen.</p>
                            <p>Bei Problemen mit dem Tool oder Wünschen für weitere Auswertungen wende dich gerne an <a href="mailto:anmeldung@prisma2025.de">anmeldung@prisma2025.de</a></p>
                        </div>
                    </div>
                </div>

                <div className='flex justify-between items-end'>
                    <h2 className='text-xl font-bold'>Gruppierung: {ordersStats.groupName}</h2>
                    {isInRequiredRole([USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT]) && <CookingGroupSelector />}
                </div>
                <hr className="h-px my-3 bg-gray-300 border-0 dark:bg-gray-700" />

                <div className="grid lg:grid-cols-5 mt-2 md:grid-cols-2 grid-cols-1 gap-6">
                    <DashboardStats title="Anmeldungen gesamt" value={new Intl.NumberFormat('de-DE').format(ordersStats.ordersTotal)} icon={<FontAwesomeIcon icon={faUsers} className='w-8 h-8'/>} description='' colorIndex={1} />
                    <DashboardStats title="Teilnehmer*innen" value={new Intl.NumberFormat('de-DE').format(ordersStats.ordersParticipants)} icon={<FontAwesomeIcon icon={faUserGroup} className='w-8 h-8'/>} description='' colorIndex={2} />
                    <DashboardStats title="DV-Helfer*innen" value={new Intl.NumberFormat('de-DE').format(ordersStats.ordersHelpers)} icon={<FontAwesomeIcon icon={faBriefcase} className='w-8 h-8'/>} description='' colorIndex={3} />
                    <DashboardStats title="Bar-Helfer*innen" value={new Intl.NumberFormat('de-DE').format(ordersStats.helpersBar)} icon={<FontAwesomeIcon icon={faMartiniGlassCitrus} className='w-8 h-8'/>} description='' colorIndex={4} />
                    <DashboardStats title="Kinder" value={new Intl.NumberFormat('de-DE').format(ordersStats.ordersChildren)} icon={<FontAwesomeIcon icon={faBaby} className='w-8 h-8'/>} description='' colorIndex={5} />
                </div>
                
                {isInRequiredRole([USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.STAFF, USER_ROLES.VERPFLEGUNG, USER_ROLES.INHALT]) && <>
                    <div className="grid lg:grid-cols-5 mt-5 md:grid-cols-2 grid-cols-1 gap-6">
                        <DashboardStats title="Gäste" value={new Intl.NumberFormat('de-DE').format(ordersStats.guests)} icon={<FontAwesomeIcon icon={faPersonChalkboard} className='w-8 h-8'/>} description='' colorIndex={2} />
                        <DashboardStats title="DV-Helfer*innen" value={new Intl.NumberFormat('de-DE').format(ordersStats.helpersDv)} icon={<FontAwesomeIcon icon={faBriefcase} className='w-8 h-8'/>} description='' colorIndex={1} />
                        <DashboardStats title="Auf/Abbau-Helfer*innen" value={new Intl.NumberFormat('de-DE').format(ordersStats.helpersConstructionDismantling)} icon={<FontAwesomeIcon icon={faPersonDigging} className='w-8 h-8'/>} description='' colorIndex={3} />
                        <DashboardStats title="Projekt-Helfer*innen" value={new Intl.NumberFormat('de-DE').format(ordersStats.helpersProject)} icon={<FontAwesomeIcon icon={faCampground} className='w-8 h-8'/>} description='' colorIndex={4} />
                        <DashboardStats title="Team" value={new Intl.NumberFormat('de-DE').format(ordersStats.helpersTeam)} icon={<FontAwesomeIcon icon={faPeopleGroup} className='w-8 h-8'/>} description='' colorIndex={5} />
                    </div>
                </>}


                {/** ---------------------- Checkin-Status ------------------------- */}
                <div className="grid lg:grid-cols-2 mt-4 grid-cols-1 gap-6">
                    <CheckinStatusByItemsBarChart 
                        guests={ordersStats.guests} 
                        guestsCheckedIn={ordersStats.guestsCheckedIn} 
                        helpersBar={ordersStats.helpersBar} 
                        helpersBarCheckedIn={ordersStats.helpersBarCheckedIn}
                        helpersConstructionDismantling={ordersStats.helpersConstructionDismantling}
                        helpersConstructionDismantlingCheckedIn={ordersStats.helpersConstructionDismantlingCheckedIn}
                        helpersDv={ordersStats.helpersDv}
                        helpersDvCheckedIn={ordersStats.helpersDvCheckedIn}
                        helpersProject={ordersStats.helpersProject}
                        helpersProjectCheckedIn={ordersStats.helpersProjectCheckedIn}
                        helpersTeam={ordersStats.helpersTeam}
                        helpersTeamCheckedIn={ordersStats.helpersTeamCheckedIn}
                        ordersChildren={ordersStats.ordersChildren}
                        ordersChildrenCheckedIn={ordersStats.ordersChildrenCheckedIn}
                        ordersParticipants={ordersStats.ordersParticipants}
                        ordersParticipantsCheckedIn={ordersStats.ordersParticipantsCheckedIn}
                        showOnlyItemsForDv={!isInRequiredRole([USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.STAFF, USER_ROLES.VERPFLEGUNG, USER_ROLES.INHALT])} 
                    />
                    <CheckinStatusPieChart checkedInOrders={ordersStats.ordersTotalCheckedIn} totalOrders={ordersStats.ordersTotal} />
                </div>

                {/** ---------------------- Anmeldungen nach Tagen / Anmeldungen nach Gruppierungen ------------------------- */}
                <div className="grid lg:grid-cols-2 mt-4 grid-cols-1 gap-6">
                    <OrdersByDayChart ordersByDay={ordersStats.ordersByDay} />
                    <NumOfGroupsBarChart data={ordersStats.numOfGroups} />
                </div>
                {isInRequiredRole([USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.VERPFLEGUNG, USER_ROLES.DIOEZESANVERANTWORTLICHE]) &&
                    <>
                        <h2 className='text-xl mt-10 font-bold'>Ernährung</h2>
                        <hr className="h-px my-3 bg-gray-300 border-0 dark:bg-gray-700" />
                            
                        {/** ---------------------- Different stats content 2 ------------------------- */}
                        <div className="grid lg:grid-cols-4 mt-2 md:grid-cols-2 grid-cols-1 gap-6">
                            <DashboardStats title="Anzahl Personen mit Unverträglichkeit" value={new Intl.NumberFormat('de-DE').format(ordersStats.allergiesAndDietaryRulesTotal)} icon={<FontAwesomeIcon icon={faUsers} className='w-8 h-8'/>} description='(beinhaltet Speisegebote)' colorIndex={1} />
                            <DashboardStats title="Anzahl Omnivor" value={new Intl.NumberFormat('de-DE').format(ordersStats.numOfFoodType["Omnivor (Alles)"])} icon={<FontAwesomeIcon icon={faDrumstickBite} className='w-8 h-8'/>} description='' colorIndex={2} />
                            <DashboardStats title="Anzahl Vegetarisch" value={new Intl.NumberFormat('de-DE').format(ordersStats.numOfFoodType["Vegetarisch"])} icon={<FontAwesomeIcon icon={faSeedling} className='w-8 h-8'/>} description='' colorIndex={3} />
                            <DashboardStats title="Anzahl Vegan" value={new Intl.NumberFormat('de-DE').format(ordersStats.numOfFoodType["Vegan"])} icon={<FontAwesomeIcon icon={faLeaf} className='w-8 h-8'/>} description='' colorIndex={4} />
                        </div>

                        {/** ---------------------- User source channels table  ------------------------- */}
                        <div className="grid lg:grid-cols-2 mt-4 grid-cols-1 gap-6">
                            <NumOfAllergiesList allergies={ordersStats.numOfAllergies} dietaryRules={ordersStats.numOfDietaryRules} />
                            <FoodTypeDoughnutChart data={ordersStats.numOfFoodType} />
                        </div>
                    </>
                }
            </>
            :<>
                <div className="flex items-center bg-red-500 text-white text-sm font-bold px-4 py-3 mb-10" role="alert">
                    <div className='flex justify-center'>
                    <FontAwesomeIcon icon={faCircleInfo} size='lg' className='w-8 h-8 mr-3' />
                        <div>
                            <h2>Uppsi!</h2>
                            <p>Leider haben wir beim Anlegen Deines Accounts wohl vergessen, Dir die passende Rolle zuzuweisen.</p>
                            <p>Melde Dich doch bitte kurz unter <a href="mailto:anmeldung@prisma2025.de">anmeldung@prisma2025.de</a>, damit wir das schnellstmöglich beheben können.</p>
                        </div>
                    </div>
                </div>
            </>    
            }
        </>
    )
}

export default Dashboard
