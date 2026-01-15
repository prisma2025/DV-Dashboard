import { useEffect } from 'react'
import { useDispatch } from 'react-redux'
import Charts from '../../features/charts'
import { setPageTitle } from '../../features/common/headerSlice'
import { AppDispatch } from '../../app/store'

const InternalPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();

    useEffect(() => {
        dispatch(setPageTitle({ title : "Analytics"}))
    }, [dispatch])

    return(
        <Charts />
    )
}

export default InternalPage