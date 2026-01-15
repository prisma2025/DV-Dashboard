import { useEffect } from 'react'
import { useDispatch } from 'react-redux'
import { setPageTitle } from '../../features/common/headerSlice'
import { AppDispatch } from '../../app/store'
import Users from '../../features/users'

const InternalPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();

    useEffect(() => {
        dispatch(setPageTitle({ title : "Team Members"}))
      }, [dispatch])

    return(
        <Users/>
    )
}

export default InternalPage