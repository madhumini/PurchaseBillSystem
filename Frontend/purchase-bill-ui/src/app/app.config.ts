import { provideHttpClient,
withInterceptors } 
from '@angular/common/http';


import { loadingInterceptor }
from './core/interceptors/loading.interceptor';



export const appConfig = {

providers:[

provideHttpClient(

withInterceptors([

loadingInterceptor

])

)

]

};