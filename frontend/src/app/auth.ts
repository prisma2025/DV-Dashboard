import axios, { AxiosResponse } from "axios"
import RefreshTokenResponseDto from "../types/Auth/RefreshTokenResponseDto";
import RefreshTokenRequestDto from "../types/Auth/RefreshTokenRequestDto";

const PUBLIC_ROUTES = ["login", "forgot-password", "reset-password", "confirm-email"]

const getTokens = () => ({
  accessToken: localStorage.getItem("token"),
  refreshToken: localStorage.getItem("refreshToken"),
});

const saveTokens = (accessToken:string, refreshToken:string) => {
  localStorage.setItem("token", accessToken);
  localStorage.setItem("refreshToken", refreshToken);
};

const refreshAccessToken = async () => {
  const { refreshToken } = getTokens();
  try {
      const response:AxiosResponse<RefreshTokenResponseDto> = await axios.post('/auth/refreshToken', { refreshToken } as RefreshTokenRequestDto);
      const { token: newAccessToken, refreshToken: newRefreshToken } = response.data;
      saveTokens(newAccessToken, newRefreshToken);
      axios.defaults.headers.common['Authorization'] = `Bearer ${newAccessToken}`;
      return newAccessToken;
  } catch (error) {
      console.error("Failed to refresh access token:", error);
      localStorage.clear();
      window.location.href = '/login';
      return null;
  }
};

const checkAuth = () => {
  const { accessToken, refreshToken } = getTokens();
  const isPublicPage = PUBLIC_ROUTES.some(r => window.location.href.includes(r));

  if (!accessToken && !isPublicPage){
      window.location.href = '/login';
      return;
  }else{
      axios.defaults.headers.common['Authorization'] = `Bearer ${accessToken}`;

      axios.interceptors.request.use(config => {
          document.body.classList.add('loading-indicator');
          return config;
      }, error => Promise.reject(error));

      axios.interceptors.response.use(
          response => {
              document.body.classList.remove('loading-indicator');
              return response;
          },
          async error => {
              document.body.classList.remove('loading-indicator');
              if (error.response && error.response.status === 401 && refreshToken) {
                  const newAccessToken = await refreshAccessToken();
                  if (newAccessToken) {
                      error.config.headers['Authorization'] = `Bearer ${newAccessToken}`;
                      return axios(error.config);
                  }
              }

              if (error.response && error.response.status === 401) {
                  localStorage.clear();
                  window.location.href = '/login';
              }
              return Promise.reject(error);
          }
      );

      return accessToken;
  }
};

export default checkAuth;
