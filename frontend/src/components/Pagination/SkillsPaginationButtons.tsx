import React from 'react'
import { useNavigate } from 'react-router-dom';
import ChevronLeftIcon from '@heroicons/react/24/outline/ChevronLeftIcon';
import ChevronDoubleLeftIcon from '@heroicons/react/24/outline/ChevronDoubleLeftIcon';
import ChevronRightIcon from '@heroicons/react/24/outline/ChevronRightIcon';
import ChevronDoubleRightIcon from '@heroicons/react/24/outline/ChevronDoubleRightIcon';
import PaginationResult from '../../types/App/PaginationResult';
import SkillsOrder from '../../types/Orders/SkillsOrder';

interface PaginationButtonProps{
    data: PaginationResult<SkillsOrder>|undefined
}

const PaginationButtons: React.FC<PaginationButtonProps> = ({data}:PaginationButtonProps) => {
    const pageSize = 20;

    const isFirstPage = data ? data.pageNumber === 1 : true;
    const isLastPage = data ? data.pageNumber === data.totalPages : true;

    let navigate = useNavigate();
  
    return (
        <>
            {data && <div className="join">
                <button onClick={() => navigate(`?skip=0&top=${pageSize}`)} className={`join-item btn ${isFirstPage ? "btn-disabled" : ""}`}>
                    <ChevronDoubleLeftIcon className='w-5' />
                </button>
                <button onClick={() => navigate(`?skip=${(data.pageNumber-2)*pageSize}&top=${(data.pageNumber-2)*pageSize+pageSize}`)} className={`join-item btn ${isFirstPage ? "btn-disabled" : ""}`}>
                    <ChevronLeftIcon className='w-5' />
                </button>
                <button className='join-item btn btn-active'>{data.pageNumber}</button>
                <button onClick={() => navigate(`?skip=${data.pageNumber*pageSize}&top=${data.pageNumber*pageSize+pageSize}`)} className={`join-item btn ${isLastPage ? "btn-disabled" : ""}`}>
                    <ChevronRightIcon className='w-5' />
                </button>
                <button onClick={() => navigate(`?skip=${(data.totalPages-1)*pageSize}&top=${(data.totalPages-1)*pageSize+pageSize}`)} className={`join-item btn ${isLastPage ? "btn-disabled" : ""}`}>
                    <ChevronDoubleRightIcon className='w-5' />
                </button>
            </div>
            }
        </>
    )
}

export default PaginationButtons;
