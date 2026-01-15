import React, { ReactNode } from 'react'

interface LoginLayoutProps{
    children: ReactNode;
}

const LoginLayout:React.FC<LoginLayoutProps> = ({children}:LoginLayoutProps) => {
  return (
        <div className="min-h-screen bg-base-200 flex items-center">
            <div className="card mx-auto w-full max-w-5xl  shadow-xl">
                <div className="bg-base-100 rounded-xl">
                    <div className='py-16 px-10'>
                        <div className='text-xl text-center font-bold flex justify-center pb-12'><img src="/Prisma_Wortmarke_farbe.png" alt="MoodCube-logo" className='w-2/3' /></div>
                        {children}
                    </div>
                </div>
            </div>
        </div>
  )
}

export default LoginLayout;
