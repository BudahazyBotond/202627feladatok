<?php

namespace App\Http\Requests;

use Illuminate\Contracts\Validation\ValidationRule;
use Illuminate\Foundation\Http\FormRequest;

class UpdateCountryRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * Get the validation rules that apply to the request.
     *
     * @return array<string, ValidationRule|array<mixed>|string>
     */
    public function rules(): array
    {
        return [
            "name" => ["required", "string", "max:100"],
            "category" => ["required", "string", "min:1", "max:1", "in:A,B,C,D,E,F,G"],
            "description" => ["nullable", "string", "max:255"],
            "flag_image" => ["nullable", "string", "max:255"],
            "hero_image" => ["nullable", "string", "max:255"],
            "is_region" => ["boolean"],
        ];
    }
}
