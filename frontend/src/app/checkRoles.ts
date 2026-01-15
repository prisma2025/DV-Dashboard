import DecodedAuthToken from "../types/Auth/DecodedAuthToken";
import { jwtDecode } from "jwt-decode";

const getDecodedToken = () => {
    const accessToken = localStorage.getItem("token");
    
    if(accessToken){
        const decodedToken:DecodedAuthToken = jwtDecode(accessToken);
        return decodedToken;
    }else{
        return;
    }
}


const isInRequiredRole = (requiredRoles?:string[]) => {
    const token = getDecodedToken();
    
    if(token === null){
        localStorage.clear();
        window.location.href = '/'
    }

    const userRoles = Array.isArray(token!.role) ? token!.role : [token!.role];
    const userRolesSet = new Set(userRoles);

    if(requiredRoles === null || requiredRoles === undefined){
        return true;
    }
    
    for (const reqRole of requiredRoles!){
        if(userRolesSet.has(reqRole)){
            return true;
        }
    }
    return false;
}

const hasAnyRole = () => {
    const token = getDecodedToken();
    
    if(token === null){
        localStorage.clear();
        window.location.href = '/'
    }

    const userRoles = Array.isArray(token!.role) ? token!.role : [token!.role];

    if(userRoles.length > 0  && userRoles[0]){
        return true;
    }

    return false;
}


export {isInRequiredRole, hasAnyRole};
