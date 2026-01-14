import { Component, ElementRef, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, Validators, ReactiveFormsModule } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { FluidModule } from 'primeng/fluid';
import { ImageModule } from 'primeng/image';
import { InputTextModule } from 'primeng/inputtext';
import { SelectModule } from 'primeng/select';
import { TextareaModule } from 'primeng/textarea';
import { GeneralSettingsService } from '../../pages/service/admin/general-settings/general-settings.service';
import { ToastModule } from 'primeng/toast';

@Component({
    selector: 'app-general-settings',
    imports: [InputTextModule, FluidModule, ToastModule, ButtonModule, FormsModule, TextareaModule, SelectModule, ImageModule, ReactiveFormsModule],
    templateUrl: './general-settings.component.html',
    styleUrl: './general-settings.component.scss',
    providers: [MessageService]
})
export class GeneralSettingsComponent {
    dropdownItems = [
        { name: 'True', value: true },
        { name: 'False', value: false }
    ];

    dropdownItem = null;
    @ViewChild('fileInput') fileInput!: ElementRef;
    logoPreview: string = '';
    settingsGroup: FormGroup;

    constructor(
        private generalService: GeneralSettingsService,
        private messageServices: MessageService,
        private FormG: FormBuilder
    ) {
        this.settingsGroup = FormG.group({
            storeName: ['', Validators.required],
            currency: ['', Validators.required],
            timezone: ['', Validators.required],
            slogan: ['', Validators.required],
            contactEmail: ['', [Validators.required, Validators.email]],
            contactPhone: ['', Validators.required],
            address: ['', Validators.required],
            logoUrl: [null],
            isMaintenanceMode: [false, Validators.required],
            metaTitle: ['', Validators.required],
            metaDescription: ['', Validators.required],
            supportEmail: ['', [Validators.required, Validators.email]],
            supportPhone: ['', Validators.required]
        });
    }
    ngOnInit() {
        this.doGet();
    }
    openFile() {
        this.fileInput.nativeElement.click();
    }
    onFileSelected(event: any) {
        console.log('bla');
        const file: File = event.target.files[0];
        if (file) {
            const allowedTypes = ['image/jpeg', 'image/png', 'image/svg+xml'];
            if (!allowedTypes.includes(file.type)) {
                alert('Only JPG, PNG, or SVG images are allowed!');
                this.fileInput.nativeElement.value = '';
                return;
            }
            this.settingsGroup.patchValue({ logo: file });
            const reader = new FileReader();
            reader.onload = () => {
                this.logoPreview = reader.result as string;
            };
            reader.readAsDataURL(file);
            this.generalService.uploadImage(file).subscribe({
                next: (res) => {
                    this.settingsGroup.patchValue({ logoUrl: res.url });
                },
                error: () => {
                    alert('Image upload failed');
                }
            });
        }
    }

    doGet() {
        this.generalService.getInformaion().subscribe({
            next: (res) => {
                this.settingsGroup.patchValue(res);
                if (res.logoUrl) {
                this.logoPreview = `https://e-commerce.ap-south-1.elasticbeanstalk.com${res.logoUrl}`;
            }
            },
            error: () => {
                this.messageServices.add({ severity: 'error', summary: 'Error', detail: 'failed Get information for the Store' });
            }
        });
    }
    doPut() {
        if (this.settingsGroup.invalid) return;
        const data = this.settingsGroup.value;
        this.generalService.editInformaion(data).subscribe({
            next: () => {
                this.messageServices.add({ severity: 'success', summary: 'success', detail: 'sucess edit information for the store ' });
                this.doGet();
            },
            error: () => {
                this.messageServices.add({ severity: 'error', summary: 'Error', detail: 'failed Post information for the store ' });
            }
        });
    }
}
