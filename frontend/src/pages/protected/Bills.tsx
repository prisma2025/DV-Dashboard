import React, { useEffect } from 'react'
import { useDispatch } from 'react-redux'
import { setPageTitle } from '../../features/common/headerSlice'
import Billing from '../../features/settings/billing'
import { AppDispatch } from '../../app/store'

const InternalPage: React.FC = () =>{
    const dispatch = useDispatch<AppDispatch>()

    useEffect(() => {
        dispatch(setPageTitle({ title : "Bills"}))
    }, [dispatch])

    return(
        <Billing />
    )
}

export default InternalPage