import { useEffect } from 'react'
import { useDispatch } from 'react-redux'
import { setPageTitle } from '../../features/common/headerSlice'
import ProfileSettings from '../../features/settings/profilesettings'
import { AppDispatch } from '../../app/store'

const InternalPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();

    useEffect(() => {
        dispatch(setPageTitle({ title : "Settings"}))
      }, [dispatch])


    return(
        <ProfileSettings />
    )
}

export default InternalPage