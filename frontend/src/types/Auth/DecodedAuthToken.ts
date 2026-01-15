export default interface DecodedAuthToken{
    jiti:string,
    sub: string,
    email: string,
    role: string[],
    nbf: number,
    exp: number,
    iat: number,
    iss: string,
    aud: string,
}