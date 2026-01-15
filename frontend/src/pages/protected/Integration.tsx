import { useEffect } from 'react'
import { useDispatch } from 'react-redux'
import { setPageTitle } from '../../features/common/headerSlice'
import Integration from '../../features/integration'
import { AppDispatch } from '../../app/store'

const InternalPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();

    useEffect(() => {
        dispatch(setPageTitle({ title : "Integrations"}))
      }, [dispatch])
      
    return(
        <Integration />
    )
}

export default InternalPage