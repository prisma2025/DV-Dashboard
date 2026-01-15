import { useEffect } from 'react'
import { useDispatch } from 'react-redux'
import { setPageTitle } from '../../features/common/headerSlice'
import CookingGroups from '../../features/cookingGroups'
import { AppDispatch } from '../../app/store'

const InternalPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();

    useEffect(() => {
        dispatch(setPageTitle({ title : ""}))
      }, [dispatch])

    return(
        <CookingGroups />
    )
}

export default InternalPage