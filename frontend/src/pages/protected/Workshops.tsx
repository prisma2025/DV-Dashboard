import { useEffect } from 'react'
import { useDispatch } from 'react-redux'
import { setPageTitle } from '../../features/common/headerSlice'
import { AppDispatch } from '../../app/store'
import Workshops from '../../features/workshops'

const InternalPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();

    useEffect(() => {
        dispatch(setPageTitle({ title : ""}))
      }, [dispatch])

    return(
        <Workshops />
    )
}

export default InternalPage
