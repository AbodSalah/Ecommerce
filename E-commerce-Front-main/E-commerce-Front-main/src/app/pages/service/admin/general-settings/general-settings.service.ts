import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
export interface Settings{
    storeName: string;
    currency: string;
    timezone: string;
    slogan: string;
    contactEmail: string;
    contactPhone: string;
    address: string;
    logoUrl: string;
    isMaintenanceMode: boolean;
    metaTitle: string;
    metaDescription: string;
    supportEmail: string;
    supportPhone: string;
}

@Injectable({

  providedIn: 'root'
})
export class GeneralSettingsService {
    private apiUrl = 'https://e-commerce.ap-south-1.elasticbeanstalk.com/api/settings/general'

    constructor(private http:HttpClient) { }
    private getAuthHeaders():HttpHeaders{
        return new HttpHeaders({
            Authorization :`Bearer ${sessionStorage.getItem('auth_token')}`
        })
    }

    getInformaion():Observable<any>{
        return this.http.get<{}>(this.apiUrl)
    }
    editInformaion(data:FormData):Observable<any>{
        return this.http.put(this.apiUrl,data, {headers:this.getAuthHeaders()})
    }
    uploadImage(file: File) {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ url: string }>('https://e-commerce.ap-south-1.elasticbeanstalk.com/api/Upload/image', formData);
}

}
