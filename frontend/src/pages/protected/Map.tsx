import { useEffect } from 'react'
import { useDispatch } from 'react-redux'
import { setPageTitle } from '../../features/common/headerSlice'
import { AppDispatch } from '../../app/store'
import ParticipantsMap from '../../features/map'

const InternalPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();

    useEffect(() => {
        dispatch(setPageTitle({ title : "Karte Wohnorte der Teilnehmenden"}))
      }, [dispatch])

    return(
        <ParticipantsMap />
    )
}

export default InternalPage