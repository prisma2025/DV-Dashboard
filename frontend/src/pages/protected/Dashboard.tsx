import { useEffect } from 'react'
import { useDispatch } from 'react-redux'
import { setPageTitle } from '../../features/common/headerSlice'
import Dashboard from '../../features/dashboard/index'
import { AppDispatch } from '../../app/store'

const InternalPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>()

    useEffect(() => {
        dispatch(setPageTitle({ title : "Dashboard"}))
      }, [dispatch])

    return(
        <Dashboard />
    )
}

export default InternalPage