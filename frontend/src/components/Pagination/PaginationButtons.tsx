import React from 'react'
import { useSearchParams } from 'react-router-dom';
import ChevronLeftIcon from '@heroicons/react/24/outline/ChevronLeftIcon';
import ChevronDoubleLeftIcon from '@heroicons/react/24/outline/ChevronDoubleLeftIcon';
import ChevronRightIcon from '@heroicons/react/24/outline/ChevronRightIcon';
import ChevronDoubleRightIcon from '@heroicons/react/24/outline/ChevronDoubleRightIcon';
import PaginationResult from '../../types/App/PaginationResult';
import Order from '../../types/Orders/Order';

interface PaginationButtonProps{
    data: PaginationResult<Order>|undefined
}

const PaginationButtons: React.FC<PaginationButtonProps> = ({data}:PaginationButtonProps) => {
    const [searchParams, setSearchParams] = useSearchParams();
    
    const pageSize = 20;

    const isFirstPage = data ? data.pageNumber === 1 : true;
    const isLastPage = data ? data.pageNumber === data.totalPages : true;

    const updatePage = (skip: number, top: number) => {
        const newParams = new URLSearchParams(searchParams.toString());
        newParams.set('skip', (skip).toString());
        newParams.set('top', (top).toString());
        setSearchParams(newParams);
    };

    return (
        <>
            {data && <div className="join">
                    <button onClick={() => updatePage(0, pageSize)} className={`join-item btn ${isFirstPage ? "btn-disabled" : ""}`}>
                        <ChevronDoubleLeftIcon className='w-5' />
                    </button>
                    <button onClick={() => updatePage((data.pageNumber-2)*pageSize, (data.pageNumber-2)*pageSize+pageSize)} className={`join-item btn ${isFirstPage ? "btn-disabled" : ""}`} >
                        <ChevronLeftIcon className='w-5' />
                    </button>
                    <button className="join-item btn btn-active">{data.pageNumber}</button>
                    <button onClick={() => updatePage(data.pageNumber*pageSize, data.pageNumber*pageSize+pageSize)} className={`join-item btn ${isLastPage ? "btn-disabled" : ""}`}>
                        <ChevronRightIcon className='w-5' />
                    </button>
                    <button onClick={() => updatePage((data.totalPages-1)*pageSize, (data.totalPages-1)*pageSize+pageSize)} className={`join-item btn ${isLastPage ? "btn-disabled" : ""}`}>
                        <ChevronDoubleRightIcon className='w-5' />
                    </button>
                </div>
            }
        </>
    )
}

export default PaginationButtons;
