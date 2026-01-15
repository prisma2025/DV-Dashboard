import AppRoute from '../types/App/AppRoute'
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'
import { faMartiniGlassCitrus, faBriefcase, faUtensils, faCartShopping, faUsers, faChartBar, faGear, faCampground, faUserGroup, faKitchenSet, faPeopleGroup, faGuitar, faPersonDigging, faHouseFlag, faIcons, faPersonWalking, faPersonChalkboard } from '@fortawesome/free-solid-svg-icons'
import { USER_ROLES } from '../app/roles'

const iconClasses = `h-6 w-6`
const submenuIconClasses = `h-5 w-5`

const routes : AppRoute[] = [
  {
    path: '/app/dashboard',
    icon: <FontAwesomeIcon icon={faChartBar} size='lg' className={iconClasses}/>, 
    name: 'Dashboard',
  },
  {
    path: '/app/orders',
    icon: <FontAwesomeIcon icon={faUsers} size='lg' className={iconClasses} />,
    name: 'Anmeldungen',
    roles: [ USER_ROLES.ADMIN, USER_ROLES.DIOEZESANVERANTWORTLICHE, USER_ROLES.BUNDESAMT ]
  },
  {
    path: '',
    icon: <FontAwesomeIcon icon={faUtensils} size='lg' className={iconClasses} />,
    name: 'Verpflegung',
    roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.VERPFLEGUNG],
    submenu: [
      {
        path: '/app/food/general',
        icon: <FontAwesomeIcon icon={faUtensils} size='lg' className={submenuIconClasses} />,
        name: 'Allgemein',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.VERPFLEGUNG]
      },
      {
        path: '/app/cooking-groups',
        icon: <FontAwesomeIcon icon={faKitchenSet} size='lg' className={submenuIconClasses} />,
        name: 'Kochgruppen',
        roles: [ USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.VERPFLEGUNG ]
      },
      {
        path: '/app/food/staff',
        icon: <FontAwesomeIcon icon={faPeopleGroup} size='lg' className={submenuIconClasses} />,
        name: 'Helfende',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.VERPFLEGUNG]
      },
      {
        path: '/app/food/construction',
        icon: <FontAwesomeIcon icon={faPersonDigging} size='lg' className={submenuIconClasses} />,
        name: 'Auf-/ Abbau',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.VERPFLEGUNG]
      },
    ]
  },
  {
    path: '',
    icon: <FontAwesomeIcon icon={faIcons} size='lg' className={iconClasses} />,
    name: 'Inhalt',
    roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.INHALT],
    submenu: [
      {
        path: '/app/skills',
        icon: <FontAwesomeIcon icon={faGuitar} size='lg' className={submenuIconClasses} />,
        name: 'Skills',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.INHALT]
      },
      {
        path: '/app/workshops',
        icon: <FontAwesomeIcon icon={faPersonChalkboard} size='lg' className={submenuIconClasses} />,
        name: 'Workshops',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.INHALT]
      },
      {
        path: '/app/guests',
        icon: <FontAwesomeIcon icon={faPersonWalking} size='lg' className={submenuIconClasses} />,
        name: 'Gäste',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.INHALT]
      },
    ]
  },
  {
    path: '/app/merch',
    icon: <FontAwesomeIcon icon={faCartShopping} size='lg' className={iconClasses} />,
    name: 'Merch',
    roles: [ USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT ]
  },
  {
    path: '/app/presence',
    icon: <FontAwesomeIcon icon={faHouseFlag} size='lg' className={iconClasses} />,
    name: 'Anwesenheit',
    roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.VERPFLEGUNG]
  },
  {
    path: '',
    icon: <FontAwesomeIcon icon={faBriefcase} size='lg' className={iconClasses} />,
    name: 'Helfende',
    roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.STAFF],
    submenu: [
      {
        path: '/app/staff/project',
        icon: <FontAwesomeIcon icon={faCampground} size='lg' className={submenuIconClasses} />,
        name: 'Projekthelfende',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.STAFF],
      },
      {
        path: '/app/staff/team',
        icon: <FontAwesomeIcon icon={faPeopleGroup} size='lg' className={submenuIconClasses} />,
        name: 'Projektteam',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.STAFF],
      },
      {
        path: '/app/staff/bar',
        icon: <FontAwesomeIcon icon={faMartiniGlassCitrus} size='lg' className={submenuIconClasses} />,
        name: 'Barhelfende',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.STAFF],
      },
      {
        path: '/app/staff/construction',
        icon: <FontAwesomeIcon icon={faPersonDigging} size='lg' className={submenuIconClasses} />,
        name: 'Auf-/ Abbauhelfende',
        roles: [USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT, USER_ROLES.STAFF],
      },
    ]
  },
  {
    path: '', 
    icon: <FontAwesomeIcon icon={faGear} size='lg' className={iconClasses} />,
    name: 'Admin',
    roles: [USER_ROLES.ADMIN],
    submenu : [
      {
        path: '/app/admin/users',
        icon: <FontAwesomeIcon icon={faUsers} size='lg' className={submenuIconClasses} />,
        name: 'Users',
        roles: [USER_ROLES.ADMIN],
      },
      {
        path: '/app/admin/dvs', 
        icon: <FontAwesomeIcon icon={faUserGroup} size='lg' className={submenuIconClasses} />,
        name: 'DVs',
        roles: [USER_ROLES.ADMIN],
      },
      {
        path: '/app/admin/cooking-groups',
        icon: <FontAwesomeIcon icon={faKitchenSet} size='lg' className={submenuIconClasses} />,
        name: 'Kochgruppen',
        roles: [USER_ROLES.ADMIN],
      },
    ],
  },  
]

export default routes
