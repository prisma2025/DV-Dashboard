import { useEffect } from "react"
import { useSelector, useDispatch } from 'react-redux'
import { NotificationContainer, NotificationManager } from 'react-notifications'
import PageContent from "./PageContent"
import LeftSidebar from "./LeftSidebar"
import ModalLayout from "./ModalLayout"
import { RootState, AppDispatch } from '../app/store'
import { removeNotificationMessage } from "../features/common/headerSlice"
require('react-notifications/lib/notifications.css')

const Layout: React.FC = () => {
  const dispatch = useDispatch<AppDispatch>()
  const { newNotificationMessage, newNotificationStatus } = useSelector((state: RootState) => state.header)

  useEffect(() => {
    if (newNotificationMessage !== "") {
      if (newNotificationStatus === 1) NotificationManager.success(newNotificationMessage, 'Success')
      if (newNotificationStatus === 0) NotificationManager.error(newNotificationMessage, 'Error')
      dispatch(removeNotificationMessage())
    }
  }, [newNotificationMessage, newNotificationStatus, dispatch])

  return (
    <>
      <div className="drawer lg:drawer-open">
        <input id="left-sidebar-drawer" type="checkbox" className="drawer-toggle" />
        <PageContent />
        <LeftSidebar />
      </div>

      <NotificationContainer />
      <ModalLayout />
    </>
  )
}

export default Layout
