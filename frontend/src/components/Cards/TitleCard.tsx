import Subtitle from "../Typography/Subtitle"

interface TitleCardProps {
    title:string, 
    children: React.ReactNode, 
    topMargin?:string, 
    background?:string,
    TopSideButtons?:React.ReactNode
}

const TitleCard: React.FC<TitleCardProps> = ({title, children, topMargin, background, TopSideButtons}:TitleCardProps) => {
    return(
        <div className={"card w-full p-6 shadow-xl " + (topMargin || "mt-6") + " " + (background || "bg-base-100")}>

          {/* Title for Card */}
            <Subtitle styleClass={TopSideButtons ? "inline-block" : ""}>
              {title}

              {/* Top side button, show only if present */}
              {
                  TopSideButtons && <div className="inline-block float-right">{TopSideButtons}</div>
              }
            </Subtitle>
            
            <div className="divider mt-2"></div>
        
            {/** Card Body */}
            <div className={'h-full w-full pb-6' + (background || "bg-base-100")}>
                {children}
            </div>
        </div>
        
    )
}
  
export default TitleCard